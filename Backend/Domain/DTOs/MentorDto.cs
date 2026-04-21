using Domain.Enums;

namespace Domain.DTOs;

public class MentorDto
{
    public string? Bio { get; set; }
    public string? CvUrl { get; set; }
    public decimal Price { get; set; }
    public Level ExperienceLevel { get; set; }
    public List<MentorCategoryDto> Categories { get; set; } = new();
}
