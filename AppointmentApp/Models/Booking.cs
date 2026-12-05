using AppointmentApp.Enums;

namespace AppointmentApp.Models;

public class Booking
{
    public Client Client { get; }
    public Appointment Appointment { get; }
    public DateTime BookedAt { get; }
    public Status Status { get; private set; }

    public Booking(Client client, Appointment appointment, DateTime bookedAt, Status status = Status.Active)
    {
        if (status == Status.Inactive || !Enum.IsDefined(status))
            throw new ArgumentException("Invalid booking status.");
        Client = client;
        Appointment = appointment;
        BookedAt = bookedAt;
        Status = status;
    }

    public void Cancel()
    {
        if (Status != Status.Active)
            throw new InvalidOperationException("Only confirmed bookings can be cancelled.");
        DateTime now = DateTime.Now;
        if (Appointment.StartDate - now < TimeSpan.FromHours(24))
            throw new InvalidOperationException("Bookings can only be cancelled at least 24 hours before the appointment starts.");
        Status = Status.Cancelled;
    }

    public void Close(Status status)
    {
        if (Status != Status.Active)
            throw new InvalidOperationException("This booking is already closed or cancelled.");
        if (status != Status.Completed && status != Status.NoShow)
            throw new ArgumentException("Choose Completed or No show.");
        if (Appointment.EndDate > DateTime.Now)
            throw new InvalidOperationException("Wait until the appointment has ended before closing it.");
        Status = status;
    }

    public override string ToString()
    {
        string status = Status == Status.Active ? "Confirmed" : Status == Status.NoShow ? "No show" : Status.ToString();
        return $"{Appointment} | Client: {Client.Name} | Booked: {BookedAt:yyyy-MM-dd HH:mm} | " +
               $"Booking: {status}";
    }
}
