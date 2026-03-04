using Domain.Enums;

namespace Domain.Entities;

public class MentorSlot
{
    public Guid Id { get; set; }
    public Guid MentorId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public SlotStatus Status { get; set; }

    // Navigation
    public Mentor Mentor { get; set; } = null!;
    public Appointment? Appointment { get; set; }
}
