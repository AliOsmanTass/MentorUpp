using Domain.Enums;

namespace Domain.Entities;

public class MentorCategory
{
    public Guid Id { get; set; }
    public Guid MentorId { get; set; }
    public Guid CategoryId { get; set; }
    public Level Level { get; set; }

    // Navigation
    public Mentor Mentor { get; set; } = null!;
    public Category Category { get; set; } = null!;
}
