using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Mentor> Mentors => Set<Mentor>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<MentorCategory> MentorCategories => Set<MentorCategory>();
    public DbSet<MentorAvailability> MentorAvailabilities => Set<MentorAvailability>();
    public DbSet<MentorSlot> Slots => Set<MentorSlot>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Campaign> Campaigns => Set<Campaign>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
