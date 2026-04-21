using Domain.DTOs;

namespace Domain.Services;

public interface ISlotService
{
    Task<IEnumerable<MentorSlotResponseDto>> GetAvailableSlotsAsync(
        Guid mentorId,
        DateTime startFrom,
        DateTime endTo);
}
