namespace AppointmentApp.Models;

public class Profession
{
    public String Name { get; set; } = "";
    public String Description { get; set; } = "";
    public bool Active { get; private set; }
    
    public void switchActive()
    {
        Active = !Active;
    }
}
