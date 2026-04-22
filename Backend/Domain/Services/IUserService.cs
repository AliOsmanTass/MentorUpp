using Domain.DTOs;

namespace Domain.Services;

public interface IUserService
{
    Task<IEnumerable<UserResponseDto>> GetAllUsersAsync();
    Task<UserResponseDto?> GetUserByIdAsync(Guid id);
    Task<UserResponseDto> UpdateUserAsync(Guid id, UpdateUserDto dto);
}
