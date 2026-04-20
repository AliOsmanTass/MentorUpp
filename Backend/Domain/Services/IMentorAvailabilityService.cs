using Domain.DTOs;

namespace Domain.Services;

public interface IMentorAvailabilityService
{
    Task<IEnumerable<MentorAvailabilityResponseDto>> GetMyAvailabilitiesAsync(Guid mentorUserId);
    Task<IEnumerable<MentorAvailabilityResponseDto>> CreateAvailabilitiesAsync(
        Guid mentorUserId,
        IEnumerable<MentorAvailabilityDto> dtos);
    Task DeleteAvailabilityAsync(Guid mentorUserId, Guid availabilityId);
    Task<int> GenerateSlotsAsync(Guid mentorUserId, SlotGenerationRequestDto dto);
}
