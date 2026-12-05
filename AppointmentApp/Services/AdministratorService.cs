using AppointmentApp.Models;
using AppointmentApp.Data;
using System.Net.Mail;
using System.Globalization;
using AppointmentApp.Enums;

namespace AppointmentApp.Services;

public class AdministratorService: Service
{
    public  AdministratorService(String clientName, Storage storage): base(clientName, 3, storage) { }

    public void AddProfession(string name, string description, bool active = true)
    {
        ValidateProfession(name, description);

        Profession profession = new Profession(name.Trim(), description.Trim(), active);

        Storage.Professions.Add(profession);
        Storage.SaveData();
    }

    public void ModifyProfession(Profession profession, string name, string description, bool? active = null)
    {
        if (!Storage.Professions.Contains(profession))
            throw new ArgumentException("The selected profession was not found.");

        ValidateProfession(name, description, profession);

        bool newActive = active ?? profession.Active;
        if (!newActive)
        {
            Psychologist? affectedPsychologist = Storage.Psychologists.FirstOrDefault(psychologist =>
                psychologist.Professions.Contains(profession)
                && !psychologist.Professions.Any(other => other != profession && other.Active));

            if (affectedPsychologist != null)
                throw new ArgumentException($"Cannot deactivate this profession: {affectedPsychologist.Name} must keep at least one active profession.");
        }

        profession.Name = name.Trim();
        profession.Description = description.Trim();
        if (profession.Active != newActive)
            profession.SwitchActive();
        Storage.SaveData();
    }

    private void ValidateProfession(string name, string description, Profession? currentProfession = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Profession name cannot be empty.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Profession description cannot be empty.");

        if (Storage.Professions.Any(profession => profession != currentProfession
            && string.Equals(profession.Name.Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("A profession with this name already exists.");
    }

    public void AddPsychologist(string name, string phoneNumber, string emailAddress,
        List<Profession> professions, bool active = true)
    {
        ValidatePsychologist(name, phoneNumber, emailAddress, professions);

        Psychologist psychologist = new Psychologist(
            name.Trim(), phoneNumber.Trim(), emailAddress.Trim(), active, professions);
        Storage.Psychologists.Add(psychologist);
        Storage.SaveData();
    }

    public void ModifyPsychologist(Psychologist psychologist, string name, string phoneNumber,
        string emailAddress, List<Profession> professions, bool? active = null)
    {
        if (!Storage.Psychologists.Contains(psychologist))
            throw new ArgumentException("The selected psychologist was not found.");

        ValidatePsychologist(name, phoneNumber, emailAddress, professions, psychologist);

        bool newActive = active ?? psychologist.Active;
        bool deactivating = psychologist.Active && !newActive;

        // Add replacements before removing old professions, so the list never becomes empty.
        foreach (Profession profession in professions)
        {
            if (!psychologist.Professions.Contains(profession))
                psychologist.AddProfession(profession);
        }

        for (int i = psychologist.Professions.Count - 1; i >= 0; i--)
        {
            if (!professions.Contains(psychologist.Professions[i]))
                psychologist.RemoveProfession(i);
        }

        psychologist.Name = name.Trim();
        psychologist.PhoneNumber = phoneNumber.Trim();
        psychologist.EmailAddress = emailAddress.Trim();
        if (psychologist.Active != newActive)
            psychologist.SwitchActive();

        if (deactivating)
        {
            foreach (Appointment appointment in Storage.Appointments)
            {
                if (appointment.Psychologist == psychologist && appointment.Status == Status.Active)
                    appointment.Status = Status.Inactive;
            }
        }
        Storage.SaveData();
    }

    private void ValidatePsychologist(string name, string phoneNumber, string emailAddress,
        List<Profession> professions, Psychologist? currentPsychologist = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Psychologist name cannot be empty.");

        if (string.IsNullOrWhiteSpace(emailAddress)
            || !MailAddress.TryCreate(emailAddress.Trim(), out MailAddress? address)
            || address.Address != emailAddress.Trim())
            throw new ArgumentException("Enter a valid email address, for example name@example.com.");

        if (Storage.Psychologists.Any(psychologist => psychologist != currentPsychologist
            && string.Equals(psychologist.Name.Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("A psychologist with this name already exists.");

        if (professions == null || professions.Count == 0)
            throw new ArgumentException("Select at least one profession.");

        if (professions.Any(profession => !Storage.Professions.Contains(profession)))
            throw new ArgumentException("Every selected profession must exist in storage.");

        if (professions.Distinct().Count() != professions.Count)
            throw new ArgumentException("Select each profession only once.");

        if (!professions.Any(profession => profession.Active))
            throw new ArgumentException("Every psychologist must have at least one active profession.");
    }

    public string GetUsageAboutPsychologist(DateTime startDate, DateTime endDate)
    {
        ValidatePeriod(startDate, endDate);
        if (Storage.Psychologists.Count == 0) return "No psychologists found.";
        List<string> lines = new List<string> { $"Psychologist usage: {FormatPeriod(startDate, endDate)}" };
        foreach (Psychologist psychologist in Storage.Psychologists)
        {
            List<Appointment> slots = Storage.Appointments.Where(appointment => appointment.Psychologist == psychologist
                && appointment.StartDate.Date >= startDate.Date && appointment.StartDate.Date <= endDate.Date).ToList();
            double totalMinutes = slots.Sum(appointment => appointment.Duration.TotalMinutes);
            double bookedMinutes = slots.Where(appointment => Storage.Bookings.Any(booking => booking.Appointment == appointment
                && booking.Status != Status.Cancelled)).Sum(appointment => appointment.Duration.TotalMinutes);
            string usage = totalMinutes == 0 ? "N/A (no time slots)"
                : (100 * bookedMinutes / totalMinutes).ToString("0.0", CultureInfo.InvariantCulture) + "%";
            lines.Add($"{psychologist.Name} | Booked: {bookedMinutes:0.##} min | Published: {totalMinutes:0.##} min | Usage: {usage}");
        }
        return string.Join(Environment.NewLine, lines);
    }

    public string GetMostWantedProfession(DateTime startDate, DateTime endDate)
    {
        ValidatePeriod(startDate, endDate);
        if (Storage.Professions.Count == 0) return "No professions found.";
        List<string> lines = new List<string> { $"Most wanted professions: {FormatPeriod(startDate, endDate)} (including cancelled bookings)" };
        List<(Profession Profession, int Count)> statistics = new List<(Profession, int)>();
        foreach (Profession profession in Storage.Professions)
        {
            int count = Storage.Bookings.Count(booking => booking.Appointment.Profession == profession
                && booking.Appointment.StartDate.Date >= startDate.Date && booking.Appointment.StartDate.Date <= endDate.Date);
            statistics.Add((profession, count));
        }
        foreach ((Profession profession, int count) in statistics.OrderByDescending(item => item.Count)
            .ThenBy(item => item.Profession.Name, StringComparer.OrdinalIgnoreCase))
            lines.Add($"{profession.Name} | Bookings: {count}");
        return string.Join(Environment.NewLine, lines);
    }

    private string FormatPeriod(DateTime startDate, DateTime endDate)
    {
        if (startDate == DateTime.MinValue && endDate == DateTime.MaxValue)
            return "all dates";
        string start = startDate == DateTime.MinValue ? "beginning" : startDate.ToString("yyyy-MM-dd");
        string end = endDate == DateTime.MaxValue ? "no end date" : endDate.ToString("yyyy-MM-dd");
        return $"{start} - {end}";
    }

    private void ValidatePeriod(DateTime startDate, DateTime endDate)
    {
        if (endDate.Date < startDate.Date)
            throw new ArgumentException("End date cannot be before start date.");
    }
}
