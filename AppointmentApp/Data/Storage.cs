using System.Text.Json;
using System.Net.Mail;
using AppointmentApp.Enums;
using AppointmentApp.Models;

namespace AppointmentApp.Data;

public class Storage
{
    public List<Administrator> Administrators { get; } = [];
    public List<Client> Clients { get; } = [];
    public List<Psychologist> Psychologists { get; } = [];
    public List<Profession> Professions { get; } = [];
    public List<Queue> Queues { get; } = [];
    public List<Appointment> Appointments { get; } = [];
    public List<Booking> Bookings { get; } = [];
    private readonly string _filePath;

    public Storage(string? filePath = null)
    {
        _filePath = Path.GetFullPath(filePath ?? Path.Combine(AppContext.BaseDirectory, "Data", "data.json"));
        LoadData();
        ValidateLoadedData();
    }

    private void LoadData()
    {
        if (!File.Exists(_filePath)) return;
        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(_filePath));
        JsonElement data = document.RootElement;
        Dictionary<string, Client> clients = new Dictionary<string, Client>();
        Dictionary<string, Profession> professions = new Dictionary<string, Profession>();
        Dictionary<string, Psychologist> psychologists = new Dictionary<string, Psychologist>();
        Dictionary<string, Appointment> appointments = new Dictionary<string, Appointment>();

        // The assignment does not require named administrators; retain our optional admin list.
        if (data.TryGetProperty("administrators", out JsonElement administrators))
        {
            foreach (JsonElement item in administrators.EnumerateArray())
                Administrators.Add(new Administrator(RequiredString(item, "name")));
        }
        if (Administrators.Count == 0) Administrators.Add(new Administrator("Admin"));

        foreach (JsonElement item in data.GetProperty("clients").EnumerateArray())
        {
            Client client = new Client(RequiredString(item, "name"));
            clients.Add(RequiredString(item, "clientId"), client);
            Clients.Add(client);
        }
        foreach (JsonElement item in data.GetProperty("specializations").EnumerateArray())
        {
            Profession profession = new Profession(RequiredString(item, "name"), RequiredString(item, "description"), item.GetProperty("active").GetBoolean());
            professions.Add(RequiredString(item, "specId"), profession);
            Professions.Add(profession);
        }
        foreach (JsonElement item in data.GetProperty("psychologists").EnumerateArray())
        {
            List<Profession> selected = new List<Profession>();
            foreach (JsonElement id in item.GetProperty("specializationIds").EnumerateArray())
            {
                Profession profession = FindReference(professions, id, "specialization");
                if (selected.Contains(profession)) throw new InvalidDataException("Duplicate psychologist specialization.");
                selected.Add(profession);
            }
            Psychologist psychologist = new Psychologist(RequiredString(item, "name"), OptionalString(item, "phone"),
                RequiredString(item, "email"), item.GetProperty("active").GetBoolean(), selected);
            psychologists.Add(RequiredString(item, "psychologistId"), psychologist);
            Psychologists.Add(psychologist);
        }
        foreach (JsonElement item in data.GetProperty("timeSlots").EnumerateArray())
        {
            DateTime start = item.GetProperty("startTime").GetDateTime();
            int minutes = item.GetProperty("durationMinutes").GetInt32();
            if (minutes <= 0) throw new InvalidDataException("Slot duration must be positive.");
            string type = RequiredString(item, "type");
            if (type != "personal" && type != "online") throw new InvalidDataException("Slot type must be personal or online.");
            bool active = !item.TryGetProperty("active", out JsonElement activeValue) || activeValue.GetBoolean();
            Appointment appointment = new Appointment(
                FindReference(psychologists, item.GetProperty("psychologistId"), "psychologist"),
                FindReference(professions, item.GetProperty("specializationId"), "specialization"),
                start, start.AddMinutes(minutes), type == "online", item.GetProperty("price").GetInt32(),
                active ? Status.Active : Status.Inactive);
            appointments.Add(RequiredString(item, "slotId"), appointment);
            Appointments.Add(appointment);
        }
        HashSet<string> bookingIds = new HashSet<string>();
        foreach (JsonElement item in data.GetProperty("bookings").EnumerateArray())
        {
            if (!bookingIds.Add(RequiredString(item, "bookingId"))) throw new InvalidDataException("Duplicate booking ID.");
            Status status = RequiredString(item, "status") switch
            {
                "confirmed" => Status.Active, "cancelled" => Status.Cancelled,
                "completed" => Status.Completed, "no_show" => Status.NoShow,
                _ => throw new InvalidDataException("Unknown booking status.")
            };
            Bookings.Add(new Booking(FindReference(clients, item.GetProperty("clientId"), "client"),
                FindReference(appointments, item.GetProperty("slotId"), "time slot"),
                item.GetProperty("bookedAt").GetDateTime(), status));
        }
        HashSet<string> waitingIds = new HashSet<string>();
        foreach (JsonElement item in data.GetProperty("waitingList").EnumerateArray())
        {
            if (!waitingIds.Add(RequiredString(item, "waitId"))) throw new InvalidDataException("Duplicate waiting list ID.");
            Status status = RequiredString(item, "status") switch
            {
                "active" => Status.Active, "fulfilled" or "closed" => Status.Completed, "cancelled" => Status.Cancelled,
                _ => throw new InvalidDataException("Unknown waiting list status.")
            };
            JsonElement psychologist = item.GetProperty("psychologistId");
            JsonElement profession = item.GetProperty("specializationId");
            Queues.Add(new Queue(FindReference(clients, item.GetProperty("clientId"), "client"),
                psychologist.ValueKind == JsonValueKind.Null ? null : FindReference(psychologists, psychologist, "psychologist"),
                profession.ValueKind == JsonValueKind.Null ? null : FindReference(professions, profession, "specialization"),
                item.GetProperty("preferredStartDate").GetDateTime(), item.GetProperty("preferredEndDate").GetDateTime(),
                item.GetProperty("createdAt").GetDateTime(), status));
        }
    }

    private static string RequiredString(JsonElement item, string name)
    {
        if (!item.TryGetProperty(name, out JsonElement value) || value.ValueKind != JsonValueKind.String
            || string.IsNullOrWhiteSpace(value.GetString()))
            throw new InvalidDataException($"Missing or empty field: {name}.");
        return value.GetString()!;
    }

    private static string OptionalString(JsonElement item, string name) =>
        item.TryGetProperty(name, out JsonElement value) ? value.GetString() ?? "" : "";

    private static T FindReference<T>(Dictionary<string, T> items, JsonElement value, string type)
    {
        string? id = value.GetString();
        if (id == null || !items.TryGetValue(id, out T? item))
            throw new InvalidDataException($"The data file refers to a missing {type} (ID: {id}).");
        return item;
    }

    private void ValidateLoadedData()
    {
        foreach (Psychologist psychologist in Psychologists)
        {
            if (!MailAddress.TryCreate(psychologist.EmailAddress, out MailAddress? address)
                || address.Address != psychologist.EmailAddress.Trim())
                throw new InvalidDataException($"Invalid email address for {psychologist.Name}.");
            if (!psychologist.Professions.Any(profession => profession.Active))
                throw new InvalidDataException($"{psychologist.Name} must have at least one active profession.");
            List<Appointment> active = Appointments.Where(appointment => appointment.Psychologist == psychologist
                && appointment.Status == Status.Active).OrderBy(appointment => appointment.StartDate).ToList();
            for (int i = 1; i < active.Count; i++)
                if (active[i].StartDate < active[i - 1].EndDate)
                    throw new InvalidDataException($"{psychologist.Name} has overlapping active time slots.");
        }
        foreach (Booking booking in Bookings)
        {
            if (booking.BookedAt > booking.Appointment.StartDate)
                throw new InvalidDataException("A booking cannot be made after the appointment starts.");
            if ((booking.Status == Status.Completed || booking.Status == Status.NoShow) && booking.Appointment.EndDate > DateTime.Now)
                throw new InvalidDataException("Completed and no-show bookings must have ended.");
        }
        if (Bookings.Where(booking => booking.Status != Status.Cancelled).GroupBy(booking => booking.Appointment).Any(group => group.Count() > 1))
            throw new InvalidDataException("A time slot cannot have multiple non-cancelled bookings.");
        if (Queues.Where(request => request.Status == Status.Active && request.EndDate >= DateTime.Today && request.Psychologist != null)
            .GroupBy(request => (request.Client, request.Psychologist)).Any(group => group.Count() > 1))
            throw new InvalidDataException("A client cannot have multiple active waiting requests for the same psychologist.");
    }

    public void SaveData()
    {
        object data = new
        {
            administrators = Administrators.Select(person => new { name = person.Name }),
            specializations = Professions.Select(profession => new
            {
                specId = GetId(Professions, profession, "SPEC"), name = profession.Name,
                description = profession.Description, active = profession.Active
            }),
            psychologists = Psychologists.Select(person => new
            {
                psychologistId = GetId(Psychologists, person, "PSY"), name = person.Name,
                email = person.EmailAddress, phone = person.PhoneNumber, active = person.Active,
                specializationIds = person.Professions.Select(profession => GetId(Professions, profession, "SPEC"))
            }),
            clients = Clients.Select(person => new
            {
                clientId = GetId(Clients, person, "CLI"), name = person.Name
            }),
            timeSlots = Appointments.Select(appointment => new
            {
                slotId = GetId(Appointments, appointment, "SLOT"),
                psychologistId = GetId(Psychologists, appointment.Psychologist, "PSY"),
                specializationId = GetId(Professions, appointment.Profession, "SPEC"),
                startTime = appointment.StartDate, durationMinutes = (int)appointment.Duration.TotalMinutes,
                type = appointment.Online ? "online" : "personal", price = appointment.Price, active = appointment.Status == Status.Active
            }),
            bookings = Bookings.Select(booking => new
            {
                bookingId = GetId(Bookings, booking, "BOOK"), slotId = GetId(Appointments, booking.Appointment, "SLOT"),
                clientId = GetId(Clients, booking.Client, "CLI"), bookedAt = booking.BookedAt,
                status = booking.Status switch { Status.Active => "confirmed", Status.NoShow => "no_show", _ => booking.Status.ToString().ToLowerInvariant() }
            }),
            waitingList = Queues.Select(request => new
            {
                waitId = GetId(Queues, request, "WAIT"), clientId = GetId(Clients, request.Client, "CLI"),
                psychologistId = request.Psychologist == null ? null : GetId(Psychologists, request.Psychologist, "PSY"),
                specializationId = request.Profession == null ? null : GetId(Professions, request.Profession, "SPEC"),
                preferredStartDate = request.StartDate.ToString("yyyy-MM-dd"), preferredEndDate = request.EndDate.ToString("yyyy-MM-dd"),
                createdAt = request.CreatedAt,
                status = request.Status == Status.Completed ? "fulfilled" : request.Status.ToString().ToLowerInvariant()
            })
        };
        string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        File.WriteAllText(_filePath, json);
    }

    private static string GetId<T>(List<T> list, T item, string prefix) where T : class
    {
        int index = list.IndexOf(item);
        if (index == -1) throw new InvalidDataException("A referenced object is missing from storage.");
        return prefix + (index + 1);
    }
}
