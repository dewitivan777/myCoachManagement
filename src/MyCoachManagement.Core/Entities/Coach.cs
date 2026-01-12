namespace MyCoachManagement.Core.Entities;

public class Coach
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public string? Phone { get; set; }
    public string? Specialization { get; set; }
    public string? Bio { get; set; }
    public decimal HourlyRate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public Tenant Tenant { get; set; } = null!;
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}
