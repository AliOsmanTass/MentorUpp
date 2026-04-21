namespace Domain.DTOs;

public class MentorAvailabilityResponseDto
{
    public Guid Id { get; set; }
    public Guid MentorId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
}
