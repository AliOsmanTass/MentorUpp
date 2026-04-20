using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.DbConfigurations;

public class MentorAvailabilityConfiguration : IEntityTypeConfiguration<MentorAvailability>
{
    public void Configure(EntityTypeBuilder<MentorAvailability> builder)
    {
        builder.HasKey(a => a.Id);

        builder.HasOne(a => a.Mentor)
            .WithMany(m => m.Availabilities)
            .HasForeignKey(a => a.MentorId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(a => a.DayOfWeek)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(a => a.StartTime)
            .IsRequired();

        builder.Property(a => a.EndTime)
            .IsRequired();
    }
}
