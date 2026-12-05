using AppointmentApp.Data;
using AppointmentApp.Enums;
using AppointmentApp.Models;

namespace AppointmentApp.Services;

public class ClientService: Service
{
    public ClientService(String clientName, Storage storage): base(clientName, 1, storage) { }

    public override IReadOnlyList<Appointment> ListAppointments()
    {
        return ListBookings().Select(booking => booking.Appointment).Distinct().ToList();
    }

    public override IReadOnlyList<Booking> ListBookings()
    {
        return Storage.Bookings.Where(booking => booking.Client == CurrentUser).ToList();
    }

    public override IReadOnlyList<Queue> ListQueues()
    {
        return Storage.Queues
            .Where(queue => queue.Client == CurrentUser)
            .ToList();
    }

    public IReadOnlyList<Appointment> ListAvailableAppointments(Profession? profession = null,
        DateTime? date = null, Psychologist? psychologist = null)
    {
        return Storage.Appointments
            .Where(IsAppointmentAvailable)
            .Where(appointment => (profession == null || appointment.Profession == profession)
                && (date == null || appointment.StartDate.Date == date.Value.Date)
                && (psychologist == null || appointment.Psychologist == psychologist))
            .ToList();
    }

    public IReadOnlyList<Profession> ListAvailableProfessions()
    {
        return Storage.Professions
            .Where(profession => profession.Active
                && Storage.Psychologists.Any(psychologist => psychologist.Active
                    && psychologist.Professions.Contains(profession)))
            .ToList();
    }

    public IReadOnlyList<Psychologist> ListAvailablePsychologists(Profession? profession = null)
    {
        return Storage.Psychologists
            .Where(psychologist => psychologist.Active && (profession == null || psychologist.Professions.Contains(profession)))
            .ToList();
    }

    public void AddQueue(Profession? profession, Psychologist? psychologist, DateTime startDate, DateTime endDate)
    {
        if (profession == null && psychologist == null)
            throw new ArgumentException("Select a psychologist, a profession, or both.");
        if (profession != null && !ListAvailableProfessions().Contains(profession))
            throw new ArgumentException("Select an active profession with an available psychologist.");
        if (psychologist != null && !ListAvailablePsychologists(profession).Contains(psychologist))
            throw new ArgumentException("Select an active psychologist who offers the selected profession.");
        if (endDate.Date < startDate.Date || endDate.Date < DateTime.Today)
            throw new ArgumentException("The date range must be ordered and must not have expired.");
        if (psychologist != null && Storage.Queues.Any(queue => queue.Client == CurrentUser
            && queue.Psychologist == psychologist && queue.Status == Status.Active && queue.EndDate >= DateTime.Today))
            throw new InvalidOperationException("You already have an active waiting list request for this psychologist.");

        Queue request = new Queue((Client)CurrentUser, psychologist, profession, startDate, endDate, DateTime.Now);
        if (Storage.Appointments.Any(appointment => IsAppointmentAvailable(appointment) && request.Matches(appointment)
            && !HasBookingOverlap((Client)CurrentUser, appointment)))
            throw new InvalidOperationException("A matching time slot is available. Use Search / book appointments instead.");
        Storage.Queues.Add(request);
        Storage.SaveData();
    }

    public void CancelQueue(Queue request)
    {
        if (!Storage.Queues.Contains(request) || request.Client != CurrentUser)
            throw new ArgumentException("Select one of your own waiting list requests.");

        Storage.Queues.Remove(request);
        Storage.SaveData();
    }

    public Booking BookAppointment(Appointment appointment)
    {
        Booking booking = CreateBooking((Client)CurrentUser, appointment);
        Storage.SaveData();
        return booking;
    }

    public string CancelAppointment(Booking booking)
    {
        if (!Storage.Bookings.Contains(booking) || booking.Client != CurrentUser)
            throw new ArgumentException("Select one of your own bookings.");
        booking.Cancel();
        string messages = AutoBook();
        Storage.SaveData();
        return messages;
    }
}
