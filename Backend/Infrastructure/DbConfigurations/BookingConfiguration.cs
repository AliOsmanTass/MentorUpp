using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.DbConfigurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Status)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(b => b.StartTime)
            .IsRequired();

        builder.Property(b => b.EndTime)
            .IsRequired();

        builder.Property(b => b.Note)
            .HasMaxLength(500);

        builder.Property(b => b.CreatedAt)
            .HasDefaultValueSql("NOW()");

        builder.HasOne(b => b.Mentor)
            .WithMany(m => m.Bookings)
            .HasForeignKey(b => b.MentorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Mentee)
            .WithMany(u => u.MenteeBookings)
            .HasForeignKey(b => b.MenteeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
