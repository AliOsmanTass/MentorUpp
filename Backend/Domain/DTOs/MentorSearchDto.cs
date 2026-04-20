using Domain.Enums;

namespace Domain.DTOs;

public class MentorSearchDto
{
    public List<Guid>? CategoryIds { get; set; }
    public Level? ExperienceLevel { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public double? MinRating { get; set; }
    public double? MaxRating { get; set; }
    public bool OnlyAvailableSlots { get; set; }
    public DateTime? SlotStartFrom { get; set; }
    public DateTime? SlotEndTo { get; set; }
    public string? SortBy { get; set; }
    public string? SortDirection { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
