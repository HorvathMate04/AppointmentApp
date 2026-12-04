namespace AppointmentApp.Models;

public class Queue
{
    public Client? Client { get; protected set; }
    public Psychologist Psychologist { get; }
    public Profession Profession { get; }
    public DateTime StartDate { get; }
    public DateTime EndDate { get; }

    public Queue(Client? client, Psychologist psychologist, Profession profession, DateTime startDate, DateTime endDate)
    {
        Client = client;
        Psychologist = psychologist;
        Profession = profession;
        if (endDate <= startDate) throw new ArgumentException("End date must be after start date.");
        StartDate = startDate;
        EndDate = endDate;
    }

    public override string ToString()
    {
        return $"{StartDate:yyyy-MM-dd HH:mm} - {EndDate:yyyy-MM-dd HH:mm} | " +
               $"Profession: {Profession.Name} | Psychologist: {Psychologist.Name} | " +
               $"Client: {Client?.Name ?? "None"}";
    }
}
