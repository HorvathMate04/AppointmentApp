using AppointmentApp.Enums;

namespace AppointmentApp.Models;

// A published time slot. Bookings are stored separately so cancellations keep their history.
public class Appointment
{
    public Psychologist Psychologist { get; }
    public Profession Profession { get; }
    public DateTime StartDate { get; }
    public DateTime EndDate { get; }
    public bool Online { get; }
    public int Price { get; }
    public Status Status { get; set; }
    public TimeSpan Duration => EndDate - StartDate;

    public Appointment(Psychologist psychologist, Profession profession, DateTime startDate,
        DateTime endDate, bool online, int price, Status status = Status.Active)
    {
        if (endDate <= startDate) throw new ArgumentException("End date must be after start date.");
        if ((endDate - startDate).Ticks % TimeSpan.TicksPerMinute != 0)
            throw new ArgumentException("Duration must be a whole number of minutes.");
        if (price < 0) throw new ArgumentException("Price cannot be negative.");
        if (status != Status.Active && status != Status.Inactive)
            throw new ArgumentException("A time slot can only be active or inactive.");
        Psychologist = psychologist;
        Profession = profession;
        StartDate = startDate;
        EndDate = endDate;
        Online = online;
        Price = price;
        Status = status;
    }

    public override string ToString()
    {
        return $"{StartDate:yyyy-MM-dd HH:mm} - {EndDate:HH:mm} | " +
               $"Psychologist: {Psychologist.Name} | Profession: {Profession.Name} | " +
               $"{(Online ? "Online" : "In person")} | Duration: {Duration.TotalMinutes:0.##} min | " +
               $"Price: {Price} | Slot: {Status}";
    }
}
