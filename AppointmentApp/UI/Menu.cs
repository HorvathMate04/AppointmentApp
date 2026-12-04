using AppointmentApp.Services;
using AppointmentApp.Models;
using AppointmentApp.Enums;
using System.Globalization;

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
                    ShowListItems(service.ListAvailableAppointments());

                    break;
                case "2":
                    ShowListItems(service.ListAppointments());
                    Console.WriteLine("This menu item is not implemented yet.");
                    break;
                case "3":
                    // Ask for the details of a new waiting list request.
                    Console.WriteLine("This menu item is not implemented yet.");
                    break;
                case "4":
                    // List the client's waiting list requests, then ask for an ID to cancel.
                    ShowListItems(service.ListQueues());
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
                "\t2. List / manage my appointments\n" +
                "\t3. View waiting list requests\n" +
                "\t0. Exit\n" +
                "Enter a number (0-3): ");

            switch (ReadInput().Trim())
            {
                case "1":
                    ShowAppointmentForm();
                    break;
                case "2":
                {
                    IReadOnlyList<Appointment> appointments = service.ListAppointments();
                    int id = ShowListItems(appointments);
                    if (id != -1)
                        ShowAppointmentStatusMenu(appointments[id - 1]);
                    break;
                }
                case "3":
                    ShowListItems(service.ListQueues(), false);
                    break;
                case "0":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Wrong menu option! Please enter a number between 0 and 3.");
                    break;
            }
        }
    }

    private void ShowAppointmentForm()
    {
        if (_service is not PsychologistService service)
            throw new InvalidOperationException("Wrong instance of Service received!");

        Console.WriteLine("\nSelect a profession for the new appointment:");
        IReadOnlyList<Profession> professions = service.ListAvailableProfessions();
        int id = ShowListItems(professions);
        if (id == -1)
            return;

        string startInput = "";
        string endInput = "";
        string onlineInput = "y";
        string priceInput = "";
        string[] dateFormats = ["yyyy-MM-dd HH:mm", "yyyy-M-d H:mm"];
        Console.WriteLine("Press Enter to keep a value shown in brackets.");
        Console.WriteLine("Leading zeros are optional for the month, day and hour.");

        while (true)
        {
            startInput = ReadFormValue("Start (yyyy-MM-dd HH:mm)", startInput);
            endInput = ReadFormValue("End (yyyy-MM-dd HH:mm)", endInput);
            onlineInput = ReadFormValue("Online (y/n)", onlineInput);
            priceInput = ReadFormValue("Price (whole number)", priceInput);

            try
            {
                if (string.IsNullOrWhiteSpace(startInput))
                    throw new ArgumentException("Start date is required.");
                if (!DateTime.TryParseExact(startInput, dateFormats, CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out DateTime startDate))
                    throw new ArgumentException("Invalid start date. Use year-month-day hour:minute (e.g. 2026-12-5 16:00).");

                if (string.IsNullOrWhiteSpace(endInput))
                    throw new ArgumentException("End date is required.");
                if (!DateTime.TryParseExact(endInput, dateFormats, CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out DateTime endDate))
                    throw new ArgumentException("Invalid end date. Use year-month-day hour:minute (e.g. 2026-12-5 17:30).");
                if (!string.Equals(onlineInput, "y", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(onlineInput, "n", StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Enter y for online or n for in person.");
                if (!int.TryParse(priceInput, out int price))
                    throw new ArgumentException("Enter a whole number for the price.");

                bool online = string.Equals(onlineInput, "y", StringComparison.OrdinalIgnoreCase);
                service.AddAppointment(professions[id - 1], startDate, endDate, online, price);
                Console.WriteLine("Appointment added successfully.");
                return;
            }
            catch (Exception error) when (error is ArgumentException or InvalidOperationException)
            {
                Console.WriteLine(error.Message);
                Console.Write("Try again? (y/n): ");
                if (!string.Equals(ReadInput().Trim(), "y", StringComparison.OrdinalIgnoreCase))
                    return;
            }
        }
    }

    private void ShowAppointmentStatusMenu(Appointment appointment)
    {
        if (_service is not PsychologistService service)
            throw new InvalidOperationException("Wrong instance of Service received!");

        while (true)
        {
            Console.WriteLine($"\n{appointment}");
            if (appointment.Status == Status.Completed || appointment.Status == Status.NoShow
                || appointment.Status == Status.Cancelled)
            {
                Console.WriteLine("This appointment is already closed or cancelled.");
                return;
            }

            Console.Write(
                "\t1. Set active\n" +
                "\t2. Set inactive\n" +
                "\t3. Cancel appointment\n" +
                "\t4. Close as completed\n" +
                "\t5. Close as no show\n" +
                "\t0. Back\n" +
                "Enter a number (0-5): ");

            try
            {
                switch (ReadInput().Trim())
                {
                    case "1":
                        service.SetAppointmentStatus(appointment, Status.Active);
                        break;
                    case "2":
                        service.SetAppointmentStatus(appointment, Status.Inactive);
                        break;
                    case "3":
                        service.SetAppointmentStatus(appointment, Status.Cancelled);
                        break;
                    case "4":
                        service.CloseAppointment(appointment, Status.Completed);
                        break;
                    case "5":
                        service.CloseAppointment(appointment, Status.NoShow);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Wrong menu option! Please enter a number between 0 and 5.");
                        continue;
                }

                Console.WriteLine("Appointment status saved successfully.");
                return;
            }
            catch (Exception error) when (error is ArgumentException or InvalidOperationException)
            {
                Console.WriteLine(error.Message);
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
                    ShowProfessionForm();
                    break;
                case "2":
                {
                    IReadOnlyList<Profession> professions = service.ListProfessions();
                    int id = ShowListItems(professions);
                    if (id != -1)
                        ShowProfessionForm(professions[id - 1]);
                    break;
                }
                case "3":
                    ShowPsychologistForm();
                    break;
                case "4":
                {
                    IReadOnlyList<Psychologist> psychologists = service.ListPsychologists();
                    int id = ShowListItems(psychologists);
                    if (id != -1)
                        ShowPsychologistForm(psychologists[id - 1]);
                    break;
                }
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

    private void ShowProfessionForm(Profession? profession = null)
    {
        if (_service is not AdministratorService service)
            throw new InvalidOperationException("Wrong instance of Service received!");

        string name = profession?.Name ?? "";
        string description = profession?.Description ?? "";

        Console.WriteLine(profession == null ? "\nAdd profession" : "\nModify profession");
        Console.WriteLine("Press Enter to keep a value shown in brackets.");

        while (true)
        {
            name = ReadFormValue("Name", name);
            description = ReadFormValue("Description", description);

            try
            {
                if (profession == null)
                    service.AddProfession(name, description);
                else
                    service.ModifyProfession(profession, name, description);

                Console.WriteLine(profession == null ? "Profession added successfully." : "Profession updated successfully.");
                return;
            }
            catch (ArgumentException error)
            {
                Console.WriteLine(error.Message);
                Console.Write("Try again? (y/n): ");
                if (!string.Equals(ReadInput().Trim(), "y", StringComparison.OrdinalIgnoreCase))
                    return;
            }
        }
    }

    private void ShowPsychologistForm(Psychologist? psychologist = null)
    {
        if (_service is not AdministratorService service)
            throw new InvalidOperationException("Wrong instance of Service received!");

        IReadOnlyList<Profession> professions = service.ListProfessions();
        if (professions.Count == 0)
        {
            Console.WriteLine("Add a profession before adding a psychologist.");
            return;
        }

        string name = psychologist?.Name ?? "";
        string phoneNumber = psychologist?.PhoneNumber ?? "";
        string emailAddress = psychologist?.EmailAddress ?? "";
        List<Profession> selectedProfessions = psychologist?.Professions.ToList() ?? new List<Profession>();

        Console.WriteLine(psychologist == null ? "\nAdd psychologist" : "\nModify psychologist");
        Console.WriteLine("Press Enter to keep a value shown in brackets.");

        while (true)
        {
            name = ReadFormValue("Name", name);
            phoneNumber = ReadFormValue("Phone number", phoneNumber);
            emailAddress = ReadFormValue("Email address", emailAddress);

            Console.WriteLine("Professions:");
            for (int i = 0; i < professions.Count; i++)
                Console.WriteLine($"{i + 1}. {professions[i]}");

            if (selectedProfessions.Count > 0)
                Console.WriteLine($"Current selection: [{string.Join(", ", selectedProfessions.Select(profession => profession.Name))}]");
            Console.Write("Profession numbers (comma-separated, e.g. 1, 3; Enter keeps the selection): ");
            string input = ReadInput().Trim();

            try
            {
                if (input != "")
                {
                    List<Profession> selection = new List<Profession>();
                    foreach (string value in input.Split(','))
                    {
                        if (!int.TryParse(value.Trim(), out int number) || number < 1 || number > professions.Count)
                            throw new ArgumentException($"Enter profession numbers between 1 and {professions.Count}, separated by commas.");

                        selection.Add(professions[number - 1]);
                    }
                    selectedProfessions = selection;
                }

                if (psychologist == null)
                    service.AddPsychologist(name, phoneNumber, emailAddress, selectedProfessions);
                else
                    service.ModifyPsychologist(psychologist, name, phoneNumber, emailAddress, selectedProfessions);

                Console.WriteLine(psychologist == null
                    ? "Psychologist added successfully."
                    : "Psychologist updated successfully.");
                return;
            }
            catch (ArgumentException error)
            {
                Console.WriteLine(error.Message);
                Console.Write("Try again? (y/n): ");
                if (!string.Equals(ReadInput().Trim(), "y", StringComparison.OrdinalIgnoreCase))
                    return;
            }
        }
    }

    private string ReadFormValue(string label, string currentValue)
    {
        Console.Write(currentValue == "" ? $"{label}: " : $"{label} [{currentValue}]: ");
        string input = ReadInput().Trim();
        return input == "" ? currentValue : input;
    }

    private int ShowListItems<T>(IReadOnlyList<T> list, bool allowSelection = true)
    {
        if (list.Count == 0)
        {
            Console.WriteLine("No items to display.");
            return -1;
        }

        for (int i = 0; i < list.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {list[i]}");
        }

        if (!allowSelection)
        {
            Console.Write("Press Enter to return: ");
            ReadInput();
            return -1;
        }

        Console.Write("Select an item by number or press Enter to return: ");

        if (!int.TryParse(ReadInput().Trim(), out int id))
            return -1;

        if (id < 1 || id > list.Count)
            return -1;

        return id;
    }
}
