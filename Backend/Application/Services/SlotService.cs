using AutoMapper;
using Domain.DTOs;
using Domain.Repositories;
using Domain.Services;

namespace Application.Services;

public class SlotService : ISlotService
{
    private readonly ISlotRepository _slotRepository;
    private readonly IMapper _mapper;

    public SlotService(ISlotRepository slotRepository, IMapper mapper)
    {
        _slotRepository = slotRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<MentorSlotResponseDto>> GetAvailableSlotsAsync(
        Guid mentorId,
        DateTime startFrom,
        DateTime endTo)
    {
        if (mentorId == Guid.Empty)
            throw new Exception("Mentor kimligi zorunludur.");

        if (startFrom == default || endTo == default)
            throw new Exception("Baslangic ve bitis zamani zorunludur.");

        if (startFrom >= endTo)
            throw new Exception("Baslangic zamani bitis zamanindan once olmalidir.");

        var slots = await _slotRepository.GetAvailableByMentorAndRangeAsync(mentorId, startFrom, endTo);
        return _mapper.Map<IEnumerable<MentorSlotResponseDto>>(slots);
    }
}
