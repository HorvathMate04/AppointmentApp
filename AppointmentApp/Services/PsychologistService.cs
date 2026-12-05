using AppointmentApp.Enums;
using AppointmentApp.Models;
using AppointmentApp.Data;

namespace AppointmentApp.Services;

public class PsychologistService : Service
{
    public PsychologistService(string clientName, Storage storage) : base(clientName, 2, storage) { }

    public override IReadOnlyList<Appointment> ListAppointments()
    {
        return Storage.Appointments
            .Where(appointment => appointment.Psychologist == CurrentUser)
            .ToList();
    }

    public override IReadOnlyList<Booking> ListBookings()
    {
        return Storage.Bookings.Where(booking => booking.Appointment.Psychologist == CurrentUser).ToList();
    }

    public override IReadOnlyList<Queue> ListQueues()
    {
        return Storage.Queues
            .Where(queue => queue.Psychologist == CurrentUser)
            .ToList();
    }

    public IReadOnlyList<Profession> ListAvailableProfessions()
    {
        Psychologist psychologist = (Psychologist)CurrentUser;
        return psychologist.Professions
            .Where(profession => profession.Active && Storage.Professions.Contains(profession))
            .ToList();
    }

    public string AddAppointment(Profession profession, DateTime startDate, DateTime endDate, bool online, int price)
    {
        Psychologist psychologist = (Psychologist)CurrentUser;
        if (!psychologist.Active)
            throw new InvalidOperationException("Inactive psychologists cannot add appointments.");
        if (!ListAvailableProfessions().Contains(profession))
            throw new ArgumentException("Select one of your active professions.");
        if (startDate < DateTime.Now)
            throw new ArgumentException("The appointment cannot start in the past.");
        if (endDate <= startDate)
            throw new ArgumentException("The end date must be after the start date.");
        if (price < 0)
            throw new ArgumentException("Price cannot be negative.");

        CheckOverlap(startDate, endDate);

        Appointment appointment = new Appointment(psychologist, profession,
            startDate, endDate, online, price, Status.Active);
        Storage.Appointments.Add(appointment);
        string messages = AutoBook();
        Storage.SaveData();
        return messages;
    }

    public string SetAppointmentStatus(Appointment appointment, Status status)
    {
        CheckAppointmentOwner(appointment);
        if (status != Status.Active && status != Status.Inactive)
            throw new ArgumentException("Choose Active or Inactive for a time slot.");
        if (appointment.Status == status)
            return "";
        if (status == Status.Active)
        {
            if (appointment.StartDate <= DateTime.Now)
                throw new InvalidOperationException("Past or ongoing time slots cannot be reactivated.");
            if (!appointment.Psychologist.Active || !appointment.Profession.Active)
                throw new InvalidOperationException("The psychologist and profession must be active.");
            CheckOverlap(appointment.StartDate, appointment.EndDate, appointment);
        }
        appointment.Status = status;
        string messages = status == Status.Active ? AutoBook() : "";
        Storage.SaveData();
        return messages;
    }

    public void CloseAppointment(Appointment appointment, Status status)
    {
        CheckAppointmentOwner(appointment);
        Booking? booking = Storage.Bookings.FirstOrDefault(item => item.Appointment == appointment && item.Status == Status.Active);
        if (booking == null)
            throw new InvalidOperationException("This time slot has no confirmed booking to close.");
        booking.Close(status);
        Storage.SaveData();
    }

    private void CheckAppointmentOwner(Appointment appointment)
    {
        if (!Storage.Appointments.Contains(appointment) || appointment.Psychologist != CurrentUser)
            throw new ArgumentException("Select one of your own appointments.");
    }

    private void CheckOverlap(DateTime startDate, DateTime endDate, Appointment? currentAppointment = null)
    {
        if (Storage.Appointments.Any(appointment => appointment != currentAppointment
            && appointment.Psychologist == CurrentUser
            && appointment.Status == Status.Active
            && startDate < appointment.EndDate && endDate > appointment.StartDate))
            throw new InvalidOperationException("This time overlaps another appointment in your schedule.");
    }
}
