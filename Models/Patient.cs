namespace SanVicente.Models;

public class Patient
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Document { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public int Age { get; set; }
    
    public ICollection<Appointment> Appointments { get; set; }
}