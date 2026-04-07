using Application.DTOs;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Domain.Services;

namespace Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly INotificationService _notificationService;

    public AuthService(IUserRepository userRepository, INotificationService notificationService)
    {
        _userRepository = userRepository;
        _notificationService = notificationService;
    }

    public async Task<User> RegisterAsync(RegisterDto dto)
    {
        var existingUser = await _userRepository.GetByEmailAsync(dto.Email);
        if (existingUser != null)
            throw new Exception("Bu e-posta adresi zaten kullanılıyor.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            PhoneNumber = dto.PhoneNumber,
            Role = UserRole.Mentee
        };

        await _userRepository.AddAsync(user);

        // Hoş geldin emaili gönder (hata olursa kayıt işlemini etkilemez)
        try
        {
            await _notificationService.SendWelcomeEmailAsync(user.Email, user.Name);
        }
        catch (Exception)
        {
            // Email gönderim hatası kayıt işlemini bloklamaz
        }

        return user;
    }

    public async Task<User> LoginAsync(LoginDto dto)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new Exception("Geçersiz e-posta veya şifre.");

        return user;
    }
}

