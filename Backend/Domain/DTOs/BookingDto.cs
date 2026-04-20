namespace Domain.DTOs;

public class BookingDto
{
    public Guid MentorId { get; set; }
    public Guid MenteeId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string? Note { get; set; }
}
