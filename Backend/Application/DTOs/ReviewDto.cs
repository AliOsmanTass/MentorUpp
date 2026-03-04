namespace Application.DTOs;

public class ReviewDto
{
    public Guid MentorId { get; set; }
    public Guid MenteeId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
}
