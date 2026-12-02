using AppointmentApp.Models;

namespace AppointmentApp.Services;

public abstract class Service
{
    protected Person CurrentUser { get; }

    public Service(String clientName)
    {
        throw new NotImplementedException();
    }

    private Person FindUser()
    {
        throw new NotImplementedException();
    }

    public IReadOnlyList<Psychologist> ListPsychologists()
    {
        throw new NotImplementedException();
    }

    public IReadOnlyList<Profession> ListProfessions()
    {
        throw new NotImplementedException();
    }

    public IReadOnlyList<Queue> ListQueues()
    {
        throw new NotImplementedException();
    }
    
    public IReadOnlyList<Appointment> ListAppointments()
    {
        throw new NotImplementedException();
    }
    
    public void AutoBook()
    {
        throw new NotImplementedException();
    }
}