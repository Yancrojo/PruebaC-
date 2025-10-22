namespace SanVicente.Models;

public class Doctor
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Document { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Especialty { get; set; }
    
    public ICollection<Appointment> Appointments { get; set; }
    
}