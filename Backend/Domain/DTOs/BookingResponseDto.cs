using Domain.Enums;

namespace Domain.DTOs;

public class BookingResponseDto
{
    public Guid Id { get; set; }
    public Guid MentorId { get; set; }
    public string MentorName { get; set; } = string.Empty;
    public Guid MenteeId { get; set; }
    public string MenteeName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public BookingStatus Status { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal Price { get; set; }
}
