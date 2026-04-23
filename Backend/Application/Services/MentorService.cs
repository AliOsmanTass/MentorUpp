using AutoMapper;
using Domain.DTOs;
using Domain.Entities;
using Domain.Repositories;
using Domain.Services;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

public class MentorService : IMentorService
{
    private readonly IMentorRepository _mentorRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly AppDbContext _context;
    private readonly INotificationService _notificationService;

    public MentorService(
        IMentorRepository mentorRepository,
        IUserRepository userRepository,
        IMapper mapper,
        AppDbContext context,
        INotificationService notificationService)
    {
        _mentorRepository = mentorRepository;
        _userRepository = userRepository;
        _mapper = mapper;
        _context = context;
        _notificationService = notificationService;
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

    public async Task<PagedResult<MentorResponseDto>> SearchAsync(MentorSearchDto search)
    {
        var result = await _mentorRepository.SearchAsync(search);

        return new PagedResult<MentorResponseDto>
        {
            Items = _mapper.Map<IEnumerable<MentorResponseDto>>(result.Items),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        };
    }

    public async Task<MentorResponseDto> CreateMentorProfileAsync(Guid userId, MentorDto dto)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new Exception("Kullanıcı bulunamadı.");

        var existingMentor = await _mentorRepository.GetByUserIdAsync(userId);
        if (existingMentor != null)
        {
            if (!existingMentor.Approved)
                throw new Exception("Bu kullanıcının zaten bekleyen bir mentor başvurusu var.");

            throw new Exception("Bu kullanıcının zaten onaylanmış bir mentor profili var.");
        }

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

        if (dto.Categories.Count > 0)
        {
            mentor.MentorCategories = dto.Categories.Select(c => new MentorCategory
            {
                Id = Guid.NewGuid(),
                MentorId = mentor.Id,
                CategoryId = c.CategoryId,
                Level = c.Level
            }).ToList();
        }

        await _mentorRepository.AddAsync(mentor);

        var createdMentor = await _mentorRepository.GetByIdAsync(mentor.Id);
        return _mapper.Map<MentorResponseDto>(createdMentor);
    }

    public async Task<MentorApplicationStatusDto> GetMyApplicationStatusAsync(Guid userId)
    {
        var mentor = await _mentorRepository.GetByUserIdAsync(userId);
        if (mentor == null)
        {
            return new MentorApplicationStatusDto
            {
                HasApplication = false,
                ApplicationStatus = "None",
                RequiresRelogin = false,
                Message = "Henüz mentor başvurunuz bulunmuyor."
            };
        }

        if (mentor.Approved)
        {
            return new MentorApplicationStatusDto
            {
                HasApplication = true,
                ApplicationStatus = "Approved",
                RequiresRelogin = true,
                Message = "Mentor hesabınız onaylandı. Yeni yetkilerinizin aktif olması için tekrar giriş yapın."
            };
        }

        return new MentorApplicationStatusDto
        {
            HasApplication = true,
            ApplicationStatus = "Pending",
            RequiresRelogin = false,
            Message = "Mentor başvurunuz alındı. Admin onayı bekleniyor."
        };
    }

    public async Task AssignCategoriesAsync(Guid mentorId, List<MentorCategoryDto> categories)
    {
        var mentor = await _mentorRepository.GetByIdAsync(mentorId);
        if (mentor == null)
            throw new Exception("Mentor bulunamadı.");

        var existing = _context.MentorCategories.Where(mc => mc.MentorId == mentorId);
        _context.MentorCategories.RemoveRange(existing);

        var newCategories = categories.Select(c => new MentorCategory
        {
            Id = Guid.NewGuid(),
            MentorId = mentorId,
            CategoryId = c.CategoryId,
            Level = c.Level
        }).ToList();

        await _context.MentorCategories.AddRangeAsync(newCategories);
        await _context.SaveChangesAsync();
    }

    public async Task ApproveMentorAsync(Guid mentorId)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        var mentor = await _mentorRepository.GetByIdAsync(mentorId);
        if (mentor == null)
            throw new Exception("Mentor bulunamadı.");

        if (mentor.Approved)
            throw new Exception("Bu mentor zaten onaylanmış.");

        var user = await _userRepository.GetByIdAsync(mentor.UserId);
        if (user == null)
            throw new Exception("Mentorun kullanıcı kaydı bulunamadı.");

        mentor.Approved = true;
        user.Role = Domain.Enums.UserRole.Mentor;

        await _mentorRepository.UpdateAsync(mentor);
        await _userRepository.UpdateAsync(user);

        await transaction.CommitAsync();

        // Mentor onay emaili gönder (hata olursa onay işlemini geri almaz)
        try
        {
            await _notificationService.SendMentorApprovalEmailAsync(user.Email, user.Name);
        }
        catch (Exception)
        {
            // Email gönderim hatası onay işlemini bloklamaz
        }
    }

    public async Task RejectMentorAsync(Guid mentorId)
    {
        var mentor = await _mentorRepository.GetByIdAsync(mentorId);
        if (mentor == null)
            throw new Exception("Mentor bulunamadı.");

        if (mentor.Approved)
            throw new Exception("Onaylanmış mentor reddedilemez.");

        await _mentorRepository.DeleteAsync(mentorId);
    }
}

