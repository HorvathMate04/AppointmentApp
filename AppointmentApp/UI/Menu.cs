using AppointmentApp.Services;

namespace AppointmentApp.UI;

public class Menu
{
    private Service? _service;

    public Menu()
    {
        _service = null;
    }

    private void SetService(Service service)
    {
        _service = service;
    }

    public String[] Login()
    {
        throw new NotImplementedException();
    }

    public void ShowMenu()
    {
        throw new NotImplementedException();
    }

    private String ReadInput()
    {
        throw new NotImplementedException();
    }

    private void ShowClientMenu()
    {
        throw new NotImplementedException();
    }

    private void ShowPsychologistMenu()
    {
        throw new NotImplementedException();
    }

    private void ShowAdminMenu()
    {
        throw new NotImplementedException();
    }
}