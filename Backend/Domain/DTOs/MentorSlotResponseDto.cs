using Domain.Enums;

namespace Domain.DTOs;

public class MentorSlotResponseDto
{
    public Guid Id { get; set; }
    public Guid MentorId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public SlotStatus Status { get; set; }
}
