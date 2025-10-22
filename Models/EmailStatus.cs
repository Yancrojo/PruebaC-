namespace SanVicente.Models;

public class EmailStatus
{
    public int Id { get; set; }
    public string Status { get; set; }
    
    public ICollection<EmailRegistration> Emails { get; set; }
}