using AppointmentApp.Enums;

namespace AppointmentApp.Models;

public class Appointment: Queue
{
    public bool Online { get; }
    public int Price { get; }
    public Status Status { get; set; }

    public TimeSpan Duration => EndDate - StartDate;

    public Appointment(Client? client, Psychologist psychologist, Profession profession, DateTime startDate, DateTime endDate, bool online, int price, Status status): base(client, psychologist, profession, startDate, endDate)
    {
        Online = online;
        Price = price;
        Status = status;
    }

    public void AssignClient(Client client)
    {
        ArgumentNullException.ThrowIfNull(client);
        if (Client != null) throw new ArgumentException("Appointment already have a client.");
        Client = client;
    }
}
