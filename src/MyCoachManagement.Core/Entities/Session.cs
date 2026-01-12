namespace MyCoachManagement.Core.Entities;

public class Session
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int CoachId { get; set; }
    public int ClientId { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public DateTime ScheduledDate { get; set; }
    public int DurationMinutes { get; set; }
    public SessionStatus Status { get; set; } = SessionStatus.Scheduled;
    public string? Notes { get; set; }
    public decimal? Cost { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public Tenant Tenant { get; set; } = null!;
    public Coach Coach { get; set; } = null!;
    public Client Client { get; set; } = null!;
}

public enum SessionStatus
{
    Scheduled,
    Confirmed,
    InProgress,
    Completed,
    Cancelled,
    NoShow
}
