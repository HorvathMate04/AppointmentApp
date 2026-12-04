namespace AppointmentApp.Models;

public class Psychologist : Person
{
    public string PhoneNumber { get; set; }
    public string EmailAddress { get; set; }
    public bool Active { get; private set; }

    private readonly List<Profession> _professions;

    public IReadOnlyList<Profession> Professions => _professions.AsReadOnly();

    public Psychologist(
        string name,
        string phoneNumber,
        string emailAddress,
        bool active,
        List<Profession> professions
    ) : base(name)
    {
        PhoneNumber = phoneNumber;
        EmailAddress = emailAddress;
        Active = active;
        if (professions.Count == 0)
            throw new ArgumentException(
                "At least one profession is required.",
                nameof(professions));
        _professions = new List<Profession>(professions);
    }

    public void SwitchActive()
    {
        Active = !Active;
    }

    public void AddProfession(Profession newProfession)
    {
        if (_professions.Contains(newProfession)) throw new ArgumentException("Psychologist already have  this profession.");
        
        _professions.Add(newProfession);
    }

    public void RemoveProfession(int index)
    {
        if (index < 0 || index >= _professions.Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        if (_professions.Count == 1)
            throw new InvalidOperationException("Profession list can't be empty");

        _professions.RemoveAt(index);
    }

    public override string ToString()
    {
        string professionNames = string.Join(", ", _professions.Select(profession => profession.Name));

        return $"{Name} | Phone: {PhoneNumber} | Email: {EmailAddress} | " +
               $"Status: {(Active ? "Active" : "Inactive")} | Professions: {professionNames}";
    }
}
