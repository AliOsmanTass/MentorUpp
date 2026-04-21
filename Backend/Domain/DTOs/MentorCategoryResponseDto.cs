using Domain.Enums;

namespace Domain.DTOs;

public class MentorCategoryResponseDto
{
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public Level Level { get; set; }
}
