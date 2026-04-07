using Domain.Entities;
using Domain.Repositories;
using Application.DTOs;
using Domain.Services;

namespace Application.Services;

public class MentorService : IMentorService
{
    private readonly IMentorRepository _mentorRepository;
    private readonly IUserRepository _userRepository;
    private readonly INotificationService _notificationService;

    public MentorService(
        IMentorRepository mentorRepository,
        IUserRepository userRepository,
        INotificationService notificationService)
    {
        _mentorRepository = mentorRepository;
        _userRepository = userRepository;
        _notificationService = notificationService;
    }

    public async Task<IEnumerable<Mentor>> GetApprovedMentorsAsync()
    {
        return await _mentorRepository.GetApprovedMentorsAsync();
    }

    public async Task<IEnumerable<Mentor>> GetAllMentorsAsync()
    {
        return await _mentorRepository.GetAllAsync();
    }

    public async Task<Mentor?> GetMentorByIdAsync(Guid id)
    {
        return await _mentorRepository.GetByIdAsync(id);
    }

    public async Task<Mentor> CreateMentorProfileAsync(Guid userId, MentorDto dto)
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
            ExperienceLevel = dto.ExperienceLevel,
            Rating = 0,
            Approved = false
        };

        user.Role = Domain.Enums.UserRole.Mentor;
        await _userRepository.UpdateAsync(user);

        await _mentorRepository.AddAsync(mentor);
        return mentor;
    }

    public async Task ApproveMentorAsync(Guid mentorId)
    {
        var mentor = await _mentorRepository.GetByIdAsync(mentorId);
        if (mentor == null)
            throw new Exception("Mentor bulunamadı.");

        mentor.Approved = true;
        await _mentorRepository.UpdateAsync(mentor);

        // Mentor onay emaili gönder
        try
        {
            var user = mentor.User ?? await _userRepository.GetByIdAsync(mentor.UserId);
            if (user != null)
            {
                await _notificationService.SendMentorApprovalEmailAsync(user.Email, user.Name);
            }
        }
        catch (Exception)
        {
            // Email gönderim hatası onay işlemini bloklamaz
        }
    }
}

