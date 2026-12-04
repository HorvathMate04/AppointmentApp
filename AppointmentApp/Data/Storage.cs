using System.Text.Json;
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
    private readonly string _filePath;

    public Storage(string? filePath = null)
    {
        _filePath = Path.GetFullPath(filePath ?? Path.Combine(AppContext.BaseDirectory, "Data", "data.json"));
        LoadData();
    }

    private void LoadData()
    {
        if (!File.Exists(_filePath))
            return;

        string json = File.ReadAllText(_filePath);
        using JsonDocument document = JsonDocument.Parse(json);
        JsonElement data = document.RootElement;
        
        Dictionary<int, Client> clients = new Dictionary<int, Client>();
        Dictionary<int, Profession> professions = new Dictionary<int, Profession>();
        Dictionary<int, Psychologist> psychologists = new Dictionary<int, Psychologist>();

        foreach (JsonElement item in data.GetProperty("administrators").EnumerateArray())
            Administrators.Add(new Administrator(item.GetProperty("name").GetString()!));

        foreach (JsonElement item in data.GetProperty("clients").EnumerateArray())
        {
            Client client = new Client(item.GetProperty("name").GetString()!);
            clients.Add(item.GetProperty("id").GetInt32(), client);
            Clients.Add(client);
        }

        foreach (JsonElement item in data.GetProperty("professions").EnumerateArray())
        {
            Profession profession = new Profession
            {
                Name = item.GetProperty("name").GetString()!,
                Description = item.GetProperty("description").GetString()!
            };
            if (item.GetProperty("active").GetBoolean())
                profession.switchActive();

            professions.Add(item.GetProperty("id").GetInt32(), profession);
            Professions.Add(profession);
        }

        foreach (JsonElement item in data.GetProperty("psychologists").EnumerateArray())
        {
            List<Profession> selectedProfessions = new List<Profession>();
            foreach (JsonElement id in item.GetProperty("professionIds").EnumerateArray())
            {
                Profession profession = professions[id.GetInt32()];
                if (selectedProfessions.Contains(profession))
                    throw new InvalidDataException("A psychologist cannot have the same profession twice.");
                selectedProfessions.Add(profession);
            }

            Psychologist psychologist = new Psychologist(
                item.GetProperty("name").GetString()!,
                item.GetProperty("phoneNumber").GetString()!,
                item.GetProperty("emailAddress").GetString()!,
                item.GetProperty("active").GetBoolean(), selectedProfessions);

            psychologists.Add(item.GetProperty("id").GetInt32(), psychologist);
            Psychologists.Add(psychologist);
        }

        foreach (JsonElement item in data.GetProperty("queues").EnumerateArray())
        {
            Queue queue = new Queue(
                clients[item.GetProperty("clientId").GetInt32()],
                psychologists[item.GetProperty("psychologistId").GetInt32()],
                professions[item.GetProperty("professionId").GetInt32()],
                item.GetProperty("startDate").GetDateTime(),
                item.GetProperty("endDate").GetDateTime());
            Queues.Add(queue);
        }

        foreach (JsonElement item in data.GetProperty("appointments").EnumerateArray())
        {
            JsonElement clientId = item.GetProperty("clientId");
            Client? client = clientId.ValueKind == JsonValueKind.Null ? null : clients[clientId.GetInt32()];
            Status status = Enum.Parse<Status>(item.GetProperty("status").GetString()!);
            if (!Enum.IsDefined(status))
                throw new InvalidDataException("Unknown appointment status.");

            Appointment appointment = new Appointment(
                client,
                psychologists[item.GetProperty("psychologistId").GetInt32()],
                professions[item.GetProperty("professionId").GetInt32()],
                item.GetProperty("startDate").GetDateTime(),
                item.GetProperty("endDate").GetDateTime(),
                item.GetProperty("online").GetBoolean(),
                item.GetProperty("price").GetInt32(), status);
            Appointments.Add(appointment);
        }
    }

    public void SaveData()
    {
        object data = new
        {
            administrators = Administrators.Select((person, index) => new
            {
                id = index + 1, 
                name = person.Name
            }),
            clients = Clients.Select((person, index) => new
            {
                id = index + 1, 
                name = person.Name
            }),
            professions = Professions.Select((profession, index) => new
            {
                id = index + 1, 
                name = profession.Name,
                description = profession.Description, 
                active = profession.Active
            }),
            psychologists = Psychologists.Select((person, index) => new
            {
                id = index + 1, name = person.Name,
                phoneNumber = person.PhoneNumber, 
                emailAddress = person.EmailAddress,
                active = person.Active,
                professionIds = person.Professions.Select(profession => GetId(Professions, profession))
            }),
            queues = Queues.Select(queue => new
            {
                clientId = GetId(Clients, queue.Client),
                psychologistId = GetId(Psychologists, queue.Psychologist),
                professionId = GetId(Professions, queue.Profession),
                startDate = queue.StartDate, 
                endDate = queue.EndDate
            }),
            appointments = Appointments.Select(appointment => new
            {
                clientId = appointment.Client == null ? (int?)null : GetId(Clients, appointment.Client),
                psychologistId = GetId(Psychologists, appointment.Psychologist),
                professionId = GetId(Professions, appointment.Profession),
                startDate = appointment.StartDate, 
                endDate = appointment.EndDate,
                online = appointment.Online, 
                price = appointment.Price,
                status = appointment.Status.ToString()
            })
        };

        JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(data, options);
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        File.WriteAllText(_filePath, json);
    }

    // Közös segéd a kliens-, pszichológus- és szakmahivatkozások mentéséhez.
    private static int GetId<T>(List<T> list, T? item) where T : class
    {
        int index = item == null ? -1 : list.IndexOf(item);
        if (index == -1)
            throw new InvalidDataException("A referenced object is missing from storage.");
        return index + 1;
    }
}
