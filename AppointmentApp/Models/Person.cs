namespace AppointmentApp.Models;

public abstract class Person
{
    public String Name { get; set; }

    protected Person(String name)
    {
        this.Name = name;
    }

    public override string ToString()
    {
        return Name;
    }
}
