using AppointmentApp.Data;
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
        Console.Write(CurrentUser.Name);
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