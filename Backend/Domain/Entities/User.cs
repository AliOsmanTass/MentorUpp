using Domain.Enums;

namespace Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public UserRole Role { get; set; }

    // Navigation
    public Mentor? Mentor { get; set; }
    public ICollection<Booking> MenteeBookings { get; set; } = new List<Booking>();
}
