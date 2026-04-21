namespace Domain.DTOs;

public class SlotGenerationRequestDto
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int SlotDurationMinutes { get; set; }
}
