namespace Domain.Entities;

public class MentorAvailability
{
    public Guid Id { get; set; }
    public Guid MentorId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Mentor Mentor { get; set; } = null!;
}
