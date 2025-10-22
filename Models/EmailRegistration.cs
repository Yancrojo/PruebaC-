namespace SanVicente.Models;

public class EmailRegistration
{
    public int Id { get; set; }
    public int AppointmentId { get; set; }
    public DateTime SentDate { get; set; }
    public int EmailStatus { get; set; }
    
    
    public Appointment Appointment { get; set; }
    public EmailStatus Status { get; set; }
}