// See https://aka.ms/new-console-template for more information

using AppointmentApp.Data;
using AppointmentApp.Services;
using AppointmentApp.UI;

void Main()
{
    Storage storage = new Storage("Data/data.json");
    Menu menu = new Menu();
    bool logedIn = false;
    while (!logedIn)
    {
        (String name, int role) = menu.Login();
        try
        {
            switch (role)
            {
                case 1:
                    menu.SetService(new ClientService(name, storage));
                    break;
                case 2:
                    menu.SetService(new PsychologistService(name, storage));
                    break;
                case 3:
                    menu.SetService(new AdministratorService(name, storage));
                    break;
            }
            logedIn = true;
        }
        catch (KeyNotFoundException e)
        {
            Console.WriteLine(e.Message);
        }
    }
    menu.ShowMenu();
}

Main();