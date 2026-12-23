
using CinemaBooking.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Configurations;

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.ToTable("Events", table =>
        {
            table.HasCheckConstraint(
                "CK_Events_DurationMinutes",
                "[DurationMinutes] > 0");

            table.HasCheckConstraint(
                "CK_Events_AgeRating",
                "[AgeRating] IN ('0+', '6+', '12+', '16+', '18+')");
        });

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(e => e.Description);

        builder.Property(e => e.DurationMinutes)
            .IsRequired();

        builder.Property(e => e.AgeRating)
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(e => e.Genre)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(e => e.PosterUrl)
            .HasMaxLength(500);

        builder.Property(e => e.CreatedAt)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(e => e.UpdatedAt)
            .HasColumnType("datetime2(0)");

        builder.Property(e => e.IsActive)
            .HasDefaultValue(true);

        builder.HasOne(e => e.Venue)
            .WithMany(v => v.Events)
            .HasForeignKey(e => e.VenueId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.VenueId);
    }
}
