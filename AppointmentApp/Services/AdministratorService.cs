using AppointmentApp.Models;
using AppointmentApp.Data;

namespace AppointmentApp.Services;

public class AdministratorService: Service
{
    public  AdministratorService(String clientName, Storage storage): base(clientName, 3, storage) { }

    public void AddProfession()
    {
        throw new NotImplementedException();
    }

    public void ModifyProfession()
    {
        throw new NotImplementedException();
    }

    public void AddPsychologist()
    {
        throw new NotImplementedException();
    }

    public void ModifyPsychologist()
    {
        throw new NotImplementedException();
    }

    public String GetUsageAboutPsychologist()
    {
        throw new NotImplementedException();
    }
    
    public String GetMostWantedProfession()
    {
        throw new NotImplementedException();
    }
}