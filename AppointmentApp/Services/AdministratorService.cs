using AppointmentApp.Models;
using AppointmentApp.Data;
using System.Net.Mail;

namespace AppointmentApp.Services;

public class AdministratorService: Service
{
    public  AdministratorService(String clientName, Storage storage): base(clientName, 3, storage) { }

    public void AddProfession(string name, string description)
    {
        ValidateProfession(name, description);

        Profession profession = new Profession
        {
            Name = name.Trim(),
            Description = description.Trim()
        };
        profession.switchActive();

        Storage.Professions.Add(profession);
        Storage.SaveData();
    }

    public void ModifyProfession(Profession profession, string name, string description)
    {
        if (!Storage.Professions.Contains(profession))
            throw new ArgumentException("The selected profession was not found.");

        ValidateProfession(name, description, profession);

        profession.Name = name.Trim();
        profession.Description = description.Trim();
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

    public void AddPsychologist(string name, string phoneNumber, string emailAddress, List<Profession> professions)
    {
        ValidatePsychologist(name, phoneNumber, emailAddress, professions);

        Psychologist psychologist = new Psychologist(
            name.Trim(), phoneNumber.Trim(), emailAddress.Trim(), true, professions);
        Storage.Psychologists.Add(psychologist);
        Storage.SaveData();
    }

    public void ModifyPsychologist(Psychologist psychologist, string name, string phoneNumber,
        string emailAddress, List<Profession> professions)
    {
        if (!Storage.Psychologists.Contains(psychologist))
            throw new ArgumentException("The selected psychologist was not found.");

        ValidatePsychologist(name, phoneNumber, emailAddress, professions, psychologist);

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
        Storage.SaveData();
    }

    private void ValidatePsychologist(string name, string phoneNumber, string emailAddress,
        List<Profession> professions, Psychologist? currentPsychologist = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Psychologist name cannot be empty.");

        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException("Phone number cannot be empty.");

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
    }

    public String GetUsageAboutPsychologist()
    {
        throw new NotImplementedException();
    }
    
    public String GetMostWantedProfession()
    {
        throw new NotImplementedException();
    }
}
