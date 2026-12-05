using AppointmentApp.Data;
using AppointmentApp.Enums;
using AppointmentApp.Models;

namespace AppointmentApp.Services;

public abstract class Service
{
    protected Person CurrentUser { get; }
    protected Storage Storage;

    public Service(String userName, int role, Storage storage)
    {
        Storage = storage;
        CurrentUser = FindUser(userName, role) ?? throw new KeyNotFoundException("User not found in the selected role!");
    }

    private Person? FindUser(string userName, int role)
    {
        switch (role)
        {
            case 1:
            {
                Client? client = Storage.Clients.FirstOrDefault(c => c.Name == userName);

                if (client == null)
                {
                    client = new Client(userName);
                    Storage.Clients.Add(client);
                    Storage.SaveData();
                }
                return client;
            }

            case 2:
                return Storage.Psychologists.FirstOrDefault(p => p.Name == userName);
            case 3:
                return Storage.Administrators.FirstOrDefault(a => a.Name == userName);
            default:
                return null;
        }
    }

    public IReadOnlyList<Psychologist> ListPsychologists()
    {
        return Storage.Psychologists;
    }

    public IReadOnlyList<Profession> ListProfessions()
    {
        return Storage.Professions;
    }

    public virtual IReadOnlyList<Queue> ListQueues()
    {
        return Storage.Queues;
    }
    
    public virtual IReadOnlyList<Appointment> ListAppointments()
    {
        return Storage.Appointments;
    }
    
    public virtual IReadOnlyList<Booking> ListBookings() => Storage.Bookings;

    public string DescribeAppointment(Appointment appointment)
    {
        Booking? booking = Storage.Bookings.FirstOrDefault(item => item.Appointment == appointment && item.Status != Status.Cancelled);
        return booking == null ? $"{appointment} | Client: None" : booking.ToString();
    }

    public string AutoBook()
    {
        // The caller saves the original change and automatic bookings together.
        List<string> messages = new List<string>();
        foreach (Appointment appointment in Storage.Appointments.Where(IsAppointmentAvailable).ToList())
        {
            foreach (Queue request in Storage.Queues.Where(request => request.Matches(appointment))
                .OrderBy(request => request.CreatedAt))
            {
                try
                {
                    CreateBooking(request.Client, appointment);
                    request.Close();
                    messages.Add($"Automatically booked for {request.Client.Name}: {appointment.StartDate:yyyy-MM-dd HH:mm}.");
                    break;
                }
                catch (InvalidOperationException error)
                {
                    messages.Add($"Could not automatically book for {request.Client.Name}: {error.Message}");
                }
            }
        }
        return string.Join(Environment.NewLine, messages);
    }

    protected Booking CreateBooking(Client client, Appointment appointment)
    {
        if (!Storage.Clients.Contains(client) || !Storage.Appointments.Contains(appointment))
            throw new InvalidOperationException("The client or time slot was not found.");
        if (!IsAppointmentAvailable(appointment))
            throw new InvalidOperationException("This time slot is no longer available for booking.");
        if (HasBookingOverlap(client, appointment))
            throw new InvalidOperationException("This time overlaps an existing booking.");

        Booking booking = new Booking(client, appointment, DateTime.Now);
        Storage.Bookings.Add(booking);
        return booking;
    }

    protected bool IsAppointmentAvailable(Appointment appointment)
    {
        return appointment.Status == Status.Active
            && appointment.StartDate > DateTime.Now
            && Storage.Psychologists.Contains(appointment.Psychologist) && appointment.Psychologist.Active
            && Storage.Professions.Contains(appointment.Profession) && appointment.Profession.Active
            && !Storage.Bookings.Any(booking => booking.Appointment == appointment && booking.Status != Status.Cancelled);
    }

    protected bool HasBookingOverlap(Client client, Appointment appointment)
    {
        return Storage.Bookings.Any(booking => booking.Client == client && booking.Status == Status.Active
            && appointment.StartDate < booking.Appointment.EndDate && appointment.EndDate > booking.Appointment.StartDate);
    }
}
