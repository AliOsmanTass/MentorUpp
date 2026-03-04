namespace Domain.Entities;

public class Review
{
    public Guid Id { get; set; }
    public Guid MentorId { get; set; }
    public Guid MenteeId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Mentor Mentor { get; set; } = null!;
    public User Mentee { get; set; } = null!;
}
