using Application.DTOs;
using Domain.Entities;

namespace Domain.Services;

public interface IAuthService
{
    Task<User> RegisterAsync(RegisterDto dto);
    Task<User> LoginAsync(LoginDto dto);
}
