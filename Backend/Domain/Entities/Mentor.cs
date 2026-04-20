using Domain.Enums;

namespace Domain.Entities;

public class Mentor
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string? Bio { get; set; }
    public string? CvUrl { get; set; }
    public decimal Price { get; set; }
    public Level ExperienceLevel { get; set; }
    public double Rating { get; set; }
    public bool Approved { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public User User { get; set; } = null!;
    public ICollection<MentorCategory> MentorCategories { get; set; } = new List<MentorCategory>();
    public ICollection<MentorAvailability> Availabilities { get; set; } = new List<MentorAvailability>();
    public ICollection<MentorSlot> Slots { get; set; } = new List<MentorSlot>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Campaign> Campaigns { get; set; } = new List<Campaign>();
}
