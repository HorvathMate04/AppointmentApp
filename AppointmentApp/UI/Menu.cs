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
            catch (Exception error) when (error is FormatException or OverflowException)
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
                "\t1. Search / book available appointments\n" +
                "\t2. List / cancel my appointments\n" +
                "\t3. Join waiting list\n" +
                "\t4. List / cancel my waiting list requests\n" +
                "\t5. List psychologists\n" +
                "\t6. List professions\n" +
                "\t0. Exit\n" +
                "Enter a number (0-6): ");

            try
            {
                switch (ReadInput().Trim())
                {
                    case "1":
                        ShowAppointmentSearch();
                        break;
                    case "2":
                    {
                        IReadOnlyList<Booking> bookings = service.ListBookings();
                        int id = ShowListItems(bookings);
                        if (id != -1)
                        {
                            Console.WriteLine(service.CancelAppointment(bookings[id - 1]));
                            Console.WriteLine("Your booking has been cancelled.");
                        }
                        break;
                    }
                    case "3":
                        ShowQueueForm();
                        break;
                    case "4":
                    {
                        IReadOnlyList<Queue> requests = service.ListQueues();
                        int id = ShowListItems(requests);
                        if (id != -1)
                        {
                            service.CancelQueue(requests[id - 1]);
                            Console.WriteLine("Waiting list request cancelled successfully.");
                        }
                        break;
                    }
                    case "5":
                        ShowListItems(service.ListPsychologists(), false);
                        break;
                    case "6":
                        ShowListItems(service.ListProfessions(), false);
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Wrong menu option! Please enter a number between 0 and 6.");
                        break;
                }
            }
            catch (Exception error) when (error is ArgumentException or InvalidOperationException)
            {
                Console.WriteLine(error.Message);
            }
        }
    }

    private void ShowQueueForm()
    {
        if (_service is not ClientService service)
            throw new InvalidOperationException("Wrong instance of Service received!");
        string startInput = "";
        string endInput = "";
        Console.WriteLine("Select a psychologist, a profession, or both. Both boundary dates are included.");
        while (true)
        {
            Profession? profession = ReadOptionalFilter(service.ListAvailableProfessions(), "Profession");
            Psychologist? psychologist = ReadOptionalFilter(service.ListAvailablePsychologists(profession), "Psychologist");
            startInput = ReadFormValue("Start date (yyyy-MM-dd)", startInput);
            endInput = ReadFormValue("End date (yyyy-MM-dd)", endInput);
            try
            {
                service.AddQueue(profession, psychologist, ParseDayInput(startInput), ParseDayInput(endInput));
                Console.WriteLine("Waiting list request added successfully.");
                return;
            }
            catch (Exception error) when (error is ArgumentException or InvalidOperationException)
            {
                Console.WriteLine(error.Message);
                Console.Write("Try again? (y/n): ");
                if (!string.Equals(ReadInput().Trim(), "y", StringComparison.OrdinalIgnoreCase)) return;
            }
        }
    }

    private void ShowAppointmentSearch()
    {
        if (_service is not ClientService service)
            throw new InvalidOperationException("Wrong instance of Service received!");

        Profession? profession = ReadOptionalFilter(service.ListProfessions(), "Profession");
        Psychologist? psychologist = ReadOptionalFilter(service.ListPsychologists(), "Psychologist");
        DateTime? date = null;
        while (true)
        {
            Console.Write("Date (yyyy-MM-dd), or press Enter for any date: ");
            string input = ReadInput().Trim();
            if (input == "")
                break;
            if (DateTime.TryParseExact(input, new[] { "yyyy-MM-dd", "yyyy-M-d" },
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime selectedDate))
            {
                date = selectedDate;
                break;
            }
            Console.WriteLine("Enter a valid date, for example 2026-12-5.");
        }

        IReadOnlyList<Appointment> appointments = service.ListAvailableAppointments(profession, date, psychologist);
        int id = ShowListItems(appointments);
        if (id == -1)
            return;

        Appointment appointment = appointments[id - 1];
        Booking booking = service.BookAppointment(appointment);
        Console.WriteLine($"Appointment booked successfully:\n{booking}");
    }

    private T? ReadOptionalFilter<T>(IReadOnlyList<T> items, string label) where T : class
    {
        Console.WriteLine($"\n{label} filter:");
        for (int i = 0; i < items.Count; i++)
            Console.WriteLine($"{i + 1}. {items[i]}");

        while (true)
        {
            Console.Write("Select an item by number, or press Enter for any: ");
            string input = ReadInput().Trim();
            if (input == "")
                return null;
            if (int.TryParse(input, out int id) && id >= 1 && id <= items.Count)
                return items[id - 1];
            Console.WriteLine("Select a listed number or press Enter.");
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
                    int id = ShowListItems(appointments, format: service.DescribeAppointment);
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
        string durationInput = "";
        string onlineInput = "y";
        string priceInput = "";
        Console.WriteLine("Press Enter to keep a value shown in brackets.");
        Console.WriteLine("Leading zeros are optional for the month, day and hour.");

        while (true)
        {
            startInput = ReadFormValue("Start (yyyy-MM-dd HH:mm)", startInput);
            durationInput = ReadFormValue("Duration (minutes)", durationInput);
            onlineInput = ReadFormValue("Online (y/n)", onlineInput);
            priceInput = ReadFormValue("Price (whole number)", priceInput);

            try
            {
                DateTime startDate = ParseDateInput(startInput, "Start");
                if (!int.TryParse(durationInput, out int durationMinutes) || durationMinutes <= 0)
                    throw new ArgumentException("Duration must be a positive whole number of minutes.");
                if (durationMinutes > (DateTime.MaxValue - startDate).TotalMinutes)
                    throw new ArgumentException("The appointment end date is out of range.");
                DateTime endDate = startDate.AddMinutes(durationMinutes);
                if (!string.Equals(onlineInput, "y", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(onlineInput, "n", StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Enter y for online or n for in person.");
                if (!int.TryParse(priceInput, out int price))
                    throw new ArgumentException("Enter a whole number for the price.");

                bool online = string.Equals(onlineInput, "y", StringComparison.OrdinalIgnoreCase);
                Console.WriteLine(service.AddAppointment(professions[id - 1], startDate, endDate, online, price));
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
            Console.WriteLine($"\n{service.DescribeAppointment(appointment)}");
            Console.Write("\t1. Set slot active\n\t2. Set slot inactive\n" +
                "\t3. Close booking as completed\n\t4. Close booking as no show\n\t0. Back\nEnter a number (0-4): ");
            try
            {
                switch (ReadInput().Trim())
                {
                    case "1": Console.WriteLine(service.SetAppointmentStatus(appointment, Status.Active)); break;
                    case "2": Console.WriteLine(service.SetAppointmentStatus(appointment, Status.Inactive)); break;
                    case "3": service.CloseAppointment(appointment, Status.Completed); break;
                    case "4": service.CloseAppointment(appointment, Status.NoShow); break;
                    case "0": return;
                    default: Console.WriteLine("Choose a number between 0 and 4."); continue;
                }
                Console.WriteLine("Changes saved successfully.");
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
                    ShowStatistics(true);
                    break;
                case "6":
                    ShowStatistics(false);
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

    private void ShowStatistics(bool usage)
    {
        if (_service is not AdministratorService service)
            throw new InvalidOperationException("Wrong instance of Service received!");
        while (true)
        {
            Console.Write("Start date (yyyy-MM-dd, Enter = no lower limit): ");
            string startInput = ReadInput().Trim();
            Console.Write("End date (yyyy-MM-dd, Enter = no upper limit): ");
            string endInput = ReadInput().Trim();
            try
            {
                DateTime start = startInput == "" ? DateTime.MinValue : ParseDayInput(startInput);
                DateTime end = endInput == "" ? DateTime.MaxValue : ParseDayInput(endInput);
                Console.WriteLine(usage ? service.GetUsageAboutPsychologist(start, end) : service.GetMostWantedProfession(start, end));
                WaitForEnter();
                return;
            }
            catch (ArgumentException error)
            {
                Console.WriteLine(error.Message);
                Console.Write("Try again? (y/n): ");
                if (!string.Equals(ReadInput().Trim(), "y", StringComparison.OrdinalIgnoreCase)) return;
            }
        }
    }

    private DateTime ParseDayInput(string input)
    {
        if (!DateTime.TryParseExact(input, new[] { "yyyy-MM-dd", "yyyy-M-d" }, CultureInfo.InvariantCulture,
            DateTimeStyles.None, out DateTime date))
            throw new ArgumentException("Enter a valid date in yyyy-MM-dd format.");
        return date;
    }

    private void ShowProfessionForm(Profession? profession = null)
    {
        if (_service is not AdministratorService service)
            throw new InvalidOperationException("Wrong instance of Service received!");

        string name = profession?.Name ?? "";
        string description = profession?.Description ?? "";
        string activeInput = (profession?.Active ?? true) ? "y" : "n";

        Console.WriteLine(profession == null ? "\nAdd profession" : "\nModify profession");
        Console.WriteLine("Press Enter to keep a value shown in brackets.");

        while (true)
        {
            name = ReadFormValue("Name", name);
            description = ReadFormValue("Description", description);
            activeInput = ReadFormValue("Active (y/n)", activeInput);

            try
            {
                bool active = ParseActiveInput(activeInput);
                if (profession == null)
                    service.AddProfession(name, description, active);
                else
                    service.ModifyProfession(profession, name, description, active);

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
            WaitForEnter();
            return;
        }

        string name = psychologist?.Name ?? "";
        string phoneNumber = psychologist?.PhoneNumber ?? "";
        string emailAddress = psychologist?.EmailAddress ?? "";
        string activeInput = (psychologist?.Active ?? true) ? "y" : "n";
        List<Profession> selectedProfessions = psychologist?.Professions.ToList() ?? new List<Profession>();

        Console.WriteLine(psychologist == null ? "\nAdd psychologist" : "\nModify psychologist");
        Console.WriteLine("Press Enter to keep a value shown in brackets.");
        if (psychologist != null)
            Console.WriteLine("Deactivating a psychologist makes their active appointments inactive.");

        while (true)
        {
            name = ReadFormValue("Name", name);
            phoneNumber = ReadFormValue("Phone number (optional)", phoneNumber);
            emailAddress = ReadFormValue("Email address", emailAddress);
            activeInput = ReadFormValue("Active (y/n)", activeInput);

            Console.WriteLine("Professions:");
            for (int i = 0; i < professions.Count; i++)
                Console.WriteLine($"{i + 1}. {professions[i]}");

            if (selectedProfessions.Count > 0)
                Console.WriteLine($"Current selection: [{string.Join(", ", selectedProfessions.Select(profession => profession.Name))}]");
            Console.Write("Profession numbers (comma-separated, e.g. 1, 3; Enter keeps the selection): ");
            string input = ReadInput().Trim();

            try
            {
                bool active = ParseActiveInput(activeInput);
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
                    service.AddPsychologist(name, phoneNumber, emailAddress, selectedProfessions, active);
                else
                    service.ModifyPsychologist(psychologist, name, phoneNumber, emailAddress, selectedProfessions, active);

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

    private bool ParseActiveInput(string input)
    {
        if (string.Equals(input, "y", StringComparison.OrdinalIgnoreCase))
            return true;
        if (string.Equals(input, "n", StringComparison.OrdinalIgnoreCase))
            return false;

        throw new ArgumentException("Enter y for active or n for inactive.");
    }

    private DateTime ParseDateInput(string input, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException($"{fieldName} date is required.");

        string[] formats = ["yyyy-MM-dd HH:mm", "yyyy-M-d H:mm"];
        if (!DateTime.TryParseExact(input, formats, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime date))
            throw new ArgumentException($"Invalid {fieldName.ToLowerInvariant()} date. Use year-month-day hour:minute (e.g. 2026-12-5 16:00).");

        return date;
    }

    private string ReadFormValue(string label, string currentValue)
    {
        Console.Write(currentValue == "" ? $"{label}: " : $"{label} [{currentValue}]: ");
        string input = ReadInput().Trim();
        return input == "" ? currentValue : input;
    }

    private void WaitForEnter()
    {
        Console.Write("Press Enter to return: ");
        ReadInput();
    }

    private int ShowListItems<T>(IReadOnlyList<T> list, bool allowSelection = true, Func<T, string>? format = null)
    {
        if (list.Count == 0)
        {
            Console.WriteLine("No items to display.");
            WaitForEnter();
            return -1;
        }

        for (int i = 0; i < list.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {(format == null ? list[i]?.ToString() : format(list[i]))}");
        }

        if (!allowSelection)
        {
            WaitForEnter();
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
