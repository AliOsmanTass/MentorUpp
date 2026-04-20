using AutoMapper;
using Domain.DTOs;
using Domain.Entities;
using Domain.Repositories;
using Domain.Services;

namespace Application.Services;

public class MentorAvailabilityService : IMentorAvailabilityService
{
    private readonly IMentorAvailabilityRepository _availabilityRepository;
    private readonly IMentorRepository _mentorRepository;
    private readonly ISlotRepository _slotRepository;
    private readonly IMapper _mapper;

    public MentorAvailabilityService(
        IMentorAvailabilityRepository availabilityRepository,
        IMentorRepository mentorRepository,
        ISlotRepository slotRepository,
        IMapper mapper)
    {
        _availabilityRepository = availabilityRepository;
        _mentorRepository = mentorRepository;
        _slotRepository = slotRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<MentorAvailabilityResponseDto>> GetMyAvailabilitiesAsync(Guid mentorUserId)
    {
        if (mentorUserId == Guid.Empty)
            throw new Exception("Kullanici kimligi zorunludur.");

        var mentor = await _mentorRepository.GetByUserIdAsync(mentorUserId);
        if (mentor == null)
            throw new Exception("Mentor kaydi bulunamadi.");

        var list = await _availabilityRepository.GetByMentorIdAsync(mentor.Id);
        return _mapper.Map<IEnumerable<MentorAvailabilityResponseDto>>(list);
    }

    public async Task<IEnumerable<MentorAvailabilityResponseDto>> CreateAvailabilitiesAsync(
        Guid mentorUserId,
        IEnumerable<MentorAvailabilityDto> dtos)
    {
        if (mentorUserId == Guid.Empty)
            throw new Exception("Mentor kullanici kimligi zorunludur.");

        var dtoList = dtos?.ToList() ?? new List<MentorAvailabilityDto>();
        if (dtoList.Count == 0)
            throw new Exception("Uygunluk bilgisi zorunludur.");

        ValidateAvailabilityDtos(dtoList);

        var mentor = await _mentorRepository.GetByUserIdAsync(mentorUserId);
        if (mentor == null || !mentor.Approved)
            throw new Exception("Mentor kaydi bulunamadi.");

        foreach (var dto in dtoList)
        {
            var hasOverlap = await _availabilityRepository.HasOverlapAsync(
                mentor.Id,
                dto.DayOfWeek,
                dto.StartTime,
                dto.EndTime);
            if (hasOverlap)
                throw new Exception("Ayni gun icin cakisan uygunluk araligi var.");
        }

        var entities = dtoList.Select(dto => new MentorAvailability
        {
            Id = Guid.NewGuid(),
            MentorId = mentor.Id,
            DayOfWeek = dto.DayOfWeek,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            CreatedAt = DateTime.UtcNow
        }).ToList();

        await _availabilityRepository.AddRangeAsync(entities);
        return _mapper.Map<IEnumerable<MentorAvailabilityResponseDto>>(entities);
    }

    public async Task DeleteAvailabilityAsync(Guid mentorUserId, Guid availabilityId)
    {
        if (mentorUserId == Guid.Empty)
            throw new Exception("Mentor kullanici kimligi zorunludur.");

        if (availabilityId == Guid.Empty)
            throw new Exception("Uygunluk kimligi zorunludur.");

        var mentor = await _mentorRepository.GetByUserIdAsync(mentorUserId);
        if (mentor == null)
            throw new Exception("Mentor kaydi bulunamadi.");

        var availability = await _availabilityRepository.GetByIdAsync(availabilityId);
        if (availability == null || availability.MentorId != mentor.Id)
            throw new Exception("Uygunluk bulunamadi.");

        await _availabilityRepository.DeleteAsync(availabilityId);
    }

    public async Task<int> GenerateSlotsAsync(Guid mentorUserId, SlotGenerationRequestDto dto)
    {
        if (mentorUserId == Guid.Empty)
            throw new Exception("Mentor kullanici kimligi zorunludur.");

        if (dto.StartDate == default || dto.EndDate == default)
            throw new Exception("Baslangic ve bitis tarihi zorunludur.");

        if (dto.StartDate.Date > dto.EndDate.Date)
            throw new Exception("Baslangic tarihi bitis tarihinden once olmalidir.");

        if (dto.SlotDurationMinutes <= 0)
            throw new Exception("Slot suresi pozitif olmalidir.");

        var mentor = await _mentorRepository.GetByUserIdAsync(mentorUserId);
        if (mentor == null || !mentor.Approved)
            throw new Exception("Mentor kaydi bulunamadi.");

        var availabilities = (await _availabilityRepository.GetByMentorIdAsync(mentor.Id)).ToList();
        if (availabilities.Count == 0)
            throw new Exception("Mentor icin uygunluk tanimi bulunamadi.");

        var slotDuration = TimeSpan.FromMinutes(dto.SlotDurationMinutes);
        var slotsToAdd = new List<MentorSlot>();

        var startDateUtc = DateTime.SpecifyKind(dto.StartDate.Date, DateTimeKind.Utc);
        var endDateUtc = DateTime.SpecifyKind(dto.EndDate.Date, DateTimeKind.Utc);

        for (var date = startDateUtc; date <= endDateUtc; date = date.AddDays(1))
        {
            var dayAvailabilities = availabilities.Where(a => a.DayOfWeek == date.DayOfWeek).ToList();
            if (dayAvailabilities.Count == 0)
                continue;

            foreach (var availability in dayAvailabilities)
            {
                var dayStart = DateTime.SpecifyKind(date.Add(availability.StartTime), DateTimeKind.Utc);
                var dayEnd = DateTime.SpecifyKind(date.Add(availability.EndTime), DateTimeKind.Utc);

                for (var slotStart = dayStart; slotStart + slotDuration <= dayEnd; slotStart = slotStart.Add(slotDuration))
                {
                    var slotEnd = slotStart.Add(slotDuration);
                    var exists = await _slotRepository.HasSlotAsync(mentor.Id, slotStart, slotEnd);
                    if (exists)
                        continue;

                    slotsToAdd.Add(new MentorSlot
                    {
                        Id = Guid.NewGuid(),
                        MentorId = mentor.Id,
                        StartTime = slotStart,
                        EndTime = slotEnd,
                        Status = Domain.Enums.SlotStatus.Available
                    });
                }
            }
        }

        if (slotsToAdd.Count == 0)
            return 0;

        await _slotRepository.AddRangeAsync(slotsToAdd);
        return slotsToAdd.Count;
    }

    private static void ValidateAvailabilityDtos(IEnumerable<MentorAvailabilityDto> dtos)
    {
        foreach (var dto in dtos)
        {
            if (dto.StartTime >= dto.EndTime)
                throw new Exception("Baslangic zamani bitis zamanindan once olmalidir.");
        }

        var grouped = dtos
            .GroupBy(d => d.DayOfWeek)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.StartTime).ToList());

        foreach (var group in grouped.Values)
        {
            for (var i = 1; i < group.Count; i++)
            {
                var previous = group[i - 1];
                var current = group[i];
                if (current.StartTime < previous.EndTime)
                    throw new Exception("Ayni gun icin cakisan uygunluk araligi var.");
            }
        }
    }
}
