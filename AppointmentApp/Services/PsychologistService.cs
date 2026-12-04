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

    public void AddAppointment(Profession profession, DateTime startDate, DateTime endDate, bool online, int price)
    {
        Psychologist psychologist = (Psychologist)CurrentUser;
        if (!psychologist.Active)
            throw new InvalidOperationException("Inactive psychologists cannot add appointments.");
        if (!ListAvailableProfessions().Contains(profession))
            throw new ArgumentException("Select one of your active professions.");
        if (startDate <= DateTime.Now)
            throw new ArgumentException("The appointment must start in the future.");
        if (endDate <= startDate)
            throw new ArgumentException("The end date must be after the start date.");
        if (price < 0)
            throw new ArgumentException("Price cannot be negative.");

        CheckOverlap(startDate, endDate);

        Appointment appointment = new Appointment(null, psychologist, profession,
            startDate, endDate, online, price, Status.Active);
        Storage.Appointments.Add(appointment);
        Storage.SaveData();
    }

    public void SetAppointmentStatus(Appointment appointment, Status status)
    {
        CheckAppointmentOwner(appointment);
        if (status != Status.Active && status != Status.Inactive && status != Status.Cancelled)
            throw new ArgumentException("Choose Active, Inactive or Cancelled, or close the appointment with an outcome.");
        if (appointment.Status == status)
            return;

        CheckAppointmentOpen(appointment);
        if (status == Status.Active)
        {
            if (appointment.StartDate <= DateTime.Now)
                throw new InvalidOperationException("Past or ongoing appointments cannot be reactivated.");
            if (!appointment.Psychologist.Active || !ListAvailableProfessions().Contains(appointment.Profession))
                throw new InvalidOperationException("The psychologist and the assigned profession must be active.");
            CheckOverlap(appointment.StartDate, appointment.EndDate, appointment);
        }
        if (status == Status.Inactive && appointment.Client != null)
            throw new InvalidOperationException("A booked appointment cannot be made inactive. Cancel it instead.");

        appointment.Status = status;
        Storage.SaveData();
    }

    public void CloseAppointment(Appointment appointment, Status status)
    {
        CheckAppointmentOwner(appointment);
        if (status != Status.Completed && status != Status.NoShow)
            throw new ArgumentException("A closing outcome must be Completed or No show.");

        CheckAppointmentOpen(appointment);
        if (appointment.Client == null)
            throw new InvalidOperationException("Only appointments with a client can be closed.");
        if (appointment.EndDate > DateTime.Now)
            throw new InvalidOperationException("Wait until the appointment has ended before closing it.");

        appointment.Status = status;
        Storage.SaveData();
    }

    private void CheckAppointmentOwner(Appointment appointment)
    {
        if (!Storage.Appointments.Contains(appointment) || appointment.Psychologist != CurrentUser)
            throw new ArgumentException("Select one of your own appointments.");
    }

    private void CheckAppointmentOpen(Appointment appointment)
    {
        if (appointment.Status == Status.Completed || appointment.Status == Status.NoShow
            || appointment.Status == Status.Cancelled)
            throw new InvalidOperationException("This appointment is already closed or cancelled.");
    }

    private void CheckOverlap(DateTime startDate, DateTime endDate, Appointment? currentAppointment = null)
    {
        if (Storage.Appointments.Any(appointment => appointment != currentAppointment
            && appointment.Psychologist == CurrentUser
            && (appointment.Status == Status.Active || appointment.Status == Status.Inactive)
            && startDate < appointment.EndDate && endDate > appointment.StartDate))
            throw new InvalidOperationException("This time overlaps another appointment in your schedule.");
    }
}
