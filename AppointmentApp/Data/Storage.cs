using AppointmentApp.Models;

namespace AppointmentApp.Data;

public class Storage
{
    private List<Client> _clients;
    private List<Psychologist> _psychologists;
    private List<Profession> _professions;
    private List<Queue> _queues;
    private List<Appointment> _appointments;
    
    public IReadOnlyList<Client> Clients => _clients;
    public IReadOnlyList<Psychologist> Psychologists => _psychologists;
    public IReadOnlyList<Profession> Professions => _professions;
    public IReadOnlyList<Queue> Queues => _queues;
    public IReadOnlyList<Appointment> Appointments => _appointments;

    public Storage()
    {
        loadData("Data/data.json");
    }

    private void loadData(String filePath)
    {
        throw new NotImplementedException();
    }
    
    private void saveData(String filePath)
    {
        throw new NotImplementedException();
    }
}