using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.DbConfigurations;

public class MentorConfiguration : IEntityTypeConfiguration<Mentor>
{
    public void Configure(EntityTypeBuilder<Mentor> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Bio)
            .HasMaxLength(1000);

        builder.Property(m => m.CvUrl)
            .HasMaxLength(500);

        builder.Property(m => m.Price)
            .HasColumnType("decimal(18,2)");

        builder.Property(m => m.ExperienceLevel)
            .HasConversion<int>()
            .HasDefaultValue(Domain.Enums.Level.Beginner);

        builder.Property(m => m.Approved)
            .HasDefaultValue(false);

        builder.HasMany(m => m.MentorCategories)
            .WithOne(mc => mc.Mentor)
            .HasForeignKey(mc => mc.MentorId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(m => m.Slots)
            .WithOne(s => s.Mentor)
            .HasForeignKey(s => s.MentorId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(m => m.Appointments)
            .WithOne(a => a.Mentor)
            .HasForeignKey(a => a.MentorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(m => m.Bookings)
            .WithOne(b => b.Mentor)
            .HasForeignKey(b => b.MentorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(m => m.Reviews)
            .WithOne(r => r.Mentor)
            .HasForeignKey(r => r.MentorId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(m => m.Campaigns)
            .WithOne(c => c.Mentor)
            .HasForeignKey(c => c.MentorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
