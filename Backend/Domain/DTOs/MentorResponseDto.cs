using Domain.Enums;

namespace Domain.DTOs;

public class MentorResponseDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? CvUrl { get; set; }
    public decimal Price { get; set; }
    public Level ExperienceLevel { get; set; }
    public bool IsApproved { get; set; }
    public decimal? AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public List<MentorCategoryResponseDto> Categories { get; set; } = new();
}
