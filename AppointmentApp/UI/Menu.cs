using AppointmentApp.Services;

namespace AppointmentApp.UI;

public class Menu
{
    private Service? _service;

    public Menu()
    {
        _service = null;
    }

    public void SetService(Service service)
    {
        _service = service;
    }

    public (String Name, int Role) Login()
    {
        String name = "";
        int role = 0;
        while (string.IsNullOrWhiteSpace(name) || role < 1 || role > 3)
        {
            try
            {
                Console.Write("Enter your name: ");
                name = ReadInput().Trim();
                Console.Write(
                    $"Choose your role:\n" +
                    $"\t1. Client\n" +
                    $"\t2. Psychologist\n" +
                    $"\t3.Administrator\n" +
                    $"Enter a number(1-3):");
                role = int.Parse(ReadInput());
            }
            catch (Exception e)
            {
                role = 0;
                Console.WriteLine("Wrong login data! Please try again.");
            }
        }

        return (name, role);
    }

    public void ShowMenu()
    {
        switch (_service)
        {
            case ClientService:
                ShowClientMenu();
                break;
            case PsychologistService:
                ShowPsychologistMenu();
                break;
            case AdministratorService:
                ShowAdminMenu();
                break;
            default:
                throw new InvalidOperationException("Log in before opening the menu.");
        }
    }

    private String ReadInput()
    {
        return Console.ReadLine() ?? "";
    }

    private void ShowClientMenu()
    {
        if (_service is not ClientService service) throw new InvalidOperationException("Wrong instance of Service received!");

        bool exit = false;
        while (!exit)
        {
            Console.Write(
                "\nClient menu:\n" +
                "\t1. List / book available appointments\n" +
                "\t2. List / cancel my appointments\n" +
                "\t3. Join waiting list\n" +
                "\t4. List / cancel my waiting list requests\n" +
                "\t5. List psychologists\n" +
                "\t6. List professions\n" +
                "\t0. Exit\n" +
                "Enter a number (0-6): ");

            switch (ReadInput().Trim())
            {
                case "1":
                    // List available appointments, then ask for an ID to book.
                    Console.WriteLine("This menu item is not implemented yet.");
                    break;
                case "2":
                    // List the client's appointments, then ask for an ID to cancel.
                    Console.WriteLine("This menu item is not implemented yet.");
                    break;
                case "3":
                    // Ask for the details of a new waiting list request.
                    Console.WriteLine("This menu item is not implemented yet.");
                    break;
                case "4":
                    // List the client's waiting list requests, then ask for an ID to cancel.
                    Console.WriteLine("This menu item is not implemented yet.");
                    break;
                case "5":
                    Console.WriteLine("This menu item is not implemented yet.");
                    break;
                case "6":
                    Console.WriteLine("This menu item is not implemented yet.");
                    break;
                case "0":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Wrong menu option! Please enter a number between 0 and 6.");
                    break;
            }
        }
    }

    private void ShowPsychologistMenu()
    {
        if (_service is not PsychologistService service) throw new InvalidOperationException("Wrong instance of Service received!");

        bool exit = false;
        while (!exit)
        {
            Console.Write(
                "\nPsychologist menu:\n" +
                "\t1. Add appointment\n" +
                "\t2. List my appointments / change status\n" +
                "\t3. List / close my appointments\n" +
                "\t4. View waiting list requests\n" +
                "\t0. Exit\n" +
                "Enter a number (0-4): ");

            switch (ReadInput().Trim())
            {
                case "1":
                    // Ask for the details of a new appointment.
                    Console.WriteLine("This menu item is not implemented yet.");
                    break;
                case "2":
                    // List the psychologist's appointments, then ask for an ID and a new status.
                    Console.WriteLine("This menu item is not implemented yet.");
                    break;
                case "3":
                    // List the psychologist's appointments, then ask for an ID to close.
                    Console.WriteLine("This menu item is not implemented yet.");
                    break;
                case "4":
                    Console.WriteLine("This menu item is not implemented yet.");
                    break;
                case "0":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Wrong menu option! Please enter a number between 0 and 4.");
                    break;
            }
        }
    }

    private void ShowAdminMenu()
    {
        if (_service is not AdministratorService service) throw new InvalidOperationException("Wrong instance of Service received!");
        bool exit = false;
        while (!exit)
        {
            Console.Write(
                "\nAdministrator menu:\n" +
                "\t1. Add profession\n" +
                "\t2. List / modify professions\n" +
                "\t3. Add psychologist\n" +
                "\t4. List / modify psychologists\n" +
                "\t5. View psychologist usage statistics\n" +
                "\t6. View most wanted professions\n" +
                "\t0. Exit\n" +
                "Enter a number (0-6): ");

            switch (ReadInput().Trim())
            {
                case "1":
                    // Profession creation will be added here.
                    Console.WriteLine("This menu item is not implemented yet.");
                    break;
                case "2":
                    // List professions, ask for an ID, then edit. Empty input keeps the current value.
                    Console.WriteLine("This menu item is not implemented yet.");
                    break;
                case "3":
                    // Psychologist creation will be added here.
                    Console.WriteLine("This menu item is not implemented yet.");
                    break;
                case "4":
                    // List psychologists, ask for an ID, then edit. Empty input keeps the current value.
                    Console.WriteLine("This menu item is not implemented yet.");
                    break;
                case "5":
                    Console.WriteLine("This menu item is not implemented yet.");
                    break;
                case "6":
                    Console.WriteLine("This menu item is not implemented yet.");
                    break;
                case "0":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Wrong menu option! Please enter a number between 0 and 6.");
                    break;
            }
        }
    }
}
