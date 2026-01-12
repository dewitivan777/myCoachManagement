namespace MyCoachManagement.Core.Entities;

public class Tenant
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Subdomain { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public ICollection<Coach> Coaches { get; set; } = new List<Coach>();
    public ICollection<Client> Clients { get; set; } = new List<Client>();
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}
