namespace AppointmentApp.Models;

public class Profession
{
    public String Name { get; set; }
    public String Description { get; set; }
    public bool Active { get; private set; }

    public Profession(String name, String description, bool active)
    {
        Name = name;
        Description = description;
        Active = active;
    }

    public void SwitchActive()
    {
        Active = !Active;
    }

    public override string ToString()
    {
        return $"{Name} | Description: {Description} | Status: {(Active ? "Active" : "Inactive")}";
    }
}
