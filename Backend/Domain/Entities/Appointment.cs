using Domain.Enums;

namespace Domain.Entities;

public class Appointment
{
    public Guid Id { get; set; }
    public Guid MentorId { get; set; }
    public Guid MenteeId { get; set; }
    public Guid SlotId { get; set; }
    public AppointmentStatus Status { get; set; }
    public string? Note { get; set; }
    public string? ZoomLink { get; set; }
    public bool ReminderSent { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Mentor Mentor { get; set; } = null!;
    public User Mentee { get; set; } = null!;
    public MentorSlot Slot { get; set; } = null!;
}
