using Domain.Enums;

namespace Domain.DTOs;

public class MentorCategoryDto
{
    public Guid CategoryId { get; set; }
    public Level Level { get; set; }
}
