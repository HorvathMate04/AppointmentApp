using AppointmentApp.Data;

namespace AppointmentApp.Services;

public class ClientService: Service
{
    public ClientService(String clientName, Storage storage): base(clientName, 1, storage) { }
    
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