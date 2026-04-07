using AutoMapper;
using Domain.DTOs;
using Domain.Entities;
using Domain.Repositories;
using Domain.Services;

namespace Application.Services;

public class MentorService : IMentorService
{
    private readonly IMentorRepository _mentorRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public MentorService(IMentorRepository mentorRepository, IUserRepository userRepository, IMapper mapper)
    {
        _mentorRepository = mentorRepository;
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<MentorResponseDto>> GetApprovedMentorsAsync()
    {
        var mentors = await _mentorRepository.GetApprovedMentorsAsync();
        return _mapper.Map<IEnumerable<MentorResponseDto>>(mentors);
    }

    public async Task<IEnumerable<MentorResponseDto>> GetAllMentorsAsync()
    {
        var mentors = await _mentorRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<MentorResponseDto>>(mentors);
    }

    public async Task<MentorResponseDto?> GetMentorByIdAsync(Guid id)
    {
        var mentor = await _mentorRepository.GetByIdAsync(id);
        return mentor == null ? null : _mapper.Map<MentorResponseDto>(mentor);
    }

    public async Task<MentorResponseDto> CreateMentorProfileAsync(Guid userId, MentorDto dto)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new Exception("Kullanıcı bulunamadı.");

        var existingMentor = await _mentorRepository.GetByUserIdAsync(userId);
        if (existingMentor != null)
            throw new Exception("Bu kullanıcının zaten bir mentor profili var.");

        var mentor = new Mentor
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Bio = dto.Bio,
            CvUrl = dto.CvUrl,
            Price = dto.Price,
            Rating = 0,
            Approved = false
        };

        user.Role = Domain.Enums.UserRole.Mentor;
        await _userRepository.UpdateAsync(user);

        await _mentorRepository.AddAsync(mentor);
        
        var createdMentor = await _mentorRepository.GetByIdAsync(mentor.Id);
        return _mapper.Map<MentorResponseDto>(createdMentor);
    }

    public async Task ApproveMentorAsync(Guid mentorId)
    {
        var mentor = await _mentorRepository.GetByIdAsync(mentorId);
        if (mentor == null)
            throw new Exception("Mentor bulunamadı.");

        mentor.Approved = true;
        await _mentorRepository.UpdateAsync(mentor);
    }
}
