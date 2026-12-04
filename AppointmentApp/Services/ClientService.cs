using AppointmentApp.Data;
using AppointmentApp.Enums;
using AppointmentApp.Models;

namespace AppointmentApp.Services;

public class ClientService: Service
{
    public ClientService(String clientName, Storage storage): base(clientName, 1, storage) { }

    public override IReadOnlyList<Appointment> ListAppointments()
    {
        return Storage.Appointments
            .Where(appointment => appointment.Client == CurrentUser)
            .ToList();
    }

    public override IReadOnlyList<Queue> ListQueues()
    {
        return Storage.Queues
            .Where(queue => queue.Client == CurrentUser)
            .ToList();
    }

    public IReadOnlyList<Appointment> ListAvailableAppointments()
    {
        DateTime now = DateTime.Now;

        return Storage.Appointments
            .Where(appointment => appointment.Client == null
                && appointment.Status == Status.Active
                && appointment.StartDate > now
                && appointment.Psychologist.Active
                && appointment.Profession.Active)
            .ToList();
    }
    
    public void AddQueue()
    {
        throw new NotImplementedException();
    }
    
    public void CancelQueue()
    {
        throw new NotImplementedException();
    }
    
    public void BookAppointment()
    {
        throw new NotImplementedException();
    }

    public void CancelAppointment()
    {
        throw new NotImplementedException();
    }
}
