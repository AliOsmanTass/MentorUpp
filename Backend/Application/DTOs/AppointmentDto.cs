namespace Application.DTOs;

public class AppointmentDto
{
    public Guid MentorId { get; set; }
    public Guid MenteeId { get; set; }
    public Guid SlotId { get; set; }
    public string? Note { get; set; }
}
