using Domain.DTOs;
using Domain.Entities;

namespace Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    AuthResponseDto GenerateToken(User user);
}
