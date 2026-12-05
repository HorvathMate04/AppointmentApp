using AppointmentApp.Enums;

namespace AppointmentApp.Models;

public class Queue
{
    public Client Client { get; }
    public Psychologist? Psychologist { get; }
    public Profession? Profession { get; }
    public DateTime StartDate { get; }
    public DateTime EndDate { get; }
    public DateTime CreatedAt { get; }
    public Status Status { get; private set; }

    public Queue(Client client, Psychologist? psychologist, Profession? profession,
        DateTime startDate, DateTime endDate, DateTime createdAt, Status status = Status.Active)
    {
        if (psychologist == null && profession == null)
            throw new ArgumentException("Select a psychologist, a profession, or both.");
        if (endDate.Date < startDate.Date)
            throw new ArgumentException("End date cannot be before start date.");
        if (status != Status.Active && status != Status.Completed && status != Status.Cancelled)
            throw new ArgumentException("Invalid waiting list status.");
        Client = client;
        Psychologist = psychologist;
        Profession = profession;
        StartDate = startDate.Date;
        EndDate = endDate.Date;
        CreatedAt = createdAt;
        Status = status;
    }

    public bool Matches(Appointment appointment)
    {
        return Status == Status.Active
            && (Psychologist == null || Psychologist == appointment.Psychologist)
            && (Profession == null || Profession == appointment.Profession)
            && appointment.StartDate.Date >= StartDate && appointment.StartDate.Date <= EndDate;
    }

    public void Close() => Status = Status.Completed;

    public override string ToString()
    {
        string status = Status == Status.Completed ? "Fulfilled" : Status.ToString();
        return $"{StartDate:yyyy-MM-dd} - {EndDate:yyyy-MM-dd} | " +
               $"Profession: {Profession?.Name ?? "Any"} | Psychologist: {Psychologist?.Name ?? "Any"} | " +
               $"Client: {Client.Name} | Requested: {CreatedAt:yyyy-MM-dd HH:mm} | Status: {status}";
    }
}
