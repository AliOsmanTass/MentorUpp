using AutoMapper;
using Domain.DTOs;
using Domain.Repositories;
using Domain.Services;

namespace Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public UserService(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync()
    {
        var users = await _userRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<UserResponseDto>>(users);
    }

    public async Task<UserResponseDto?> GetUserByIdAsync(Guid id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        return user == null ? null : _mapper.Map<UserResponseDto>(user);
    }

    public async Task<UserResponseDto> UpdateUserAsync(Guid id, UpdateUserDto dto)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null)
            throw new Exception("Kullanici bulunamadi.");

        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new Exception("Ad alanı boş bırakılamaz.");

        user.Name = dto.Name.Trim();
        user.PhoneNumber = dto.PhoneNumber?.Trim();

        await _userRepository.UpdateAsync(user);
        return _mapper.Map<UserResponseDto>(user);
    }
}
