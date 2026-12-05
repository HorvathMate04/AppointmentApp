// See https://aka.ms/new-console-template for more information

using AppointmentApp.Data;
using AppointmentApp.Services;
using AppointmentApp.UI;
using System.Text.Json;

void Main()
{
    Storage storage;
    try
    {
        const string dataPath = "Data/data.json";
        if (!File.Exists(dataPath))
            throw new FileNotFoundException($"The data file was not found: {Path.GetFullPath(dataPath)}");
        storage = new Storage(dataPath);
    }
    catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or JsonException
        or KeyNotFoundException or ArgumentException or InvalidOperationException or FormatException or OverflowException)
    {
        Console.WriteLine($"Could not load application data: {error.Message}");
        Environment.ExitCode = 1;
        return;
    }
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
