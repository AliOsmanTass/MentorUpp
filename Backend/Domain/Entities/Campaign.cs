namespace Domain.Entities;

public class Campaign
{
    public Guid Id { get; set; }
    public Guid MentorId { get; set; }
    public int SessionCount { get; set; }
    public decimal DiscountPrice { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? EndDate { get; set; }

    // Navigation
    public Mentor Mentor { get; set; } = null!;
}
