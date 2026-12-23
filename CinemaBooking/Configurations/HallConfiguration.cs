
using CinemaBooking.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Configurations;

public class HallConfiguration : IEntityTypeConfiguration<Hall>
{
    public void Configure(EntityTypeBuilder<Hall> builder)
    {
        builder.ToTable("Halls", table =>
        {
            table.HasCheckConstraint(
                "CK_Halls_RowsCount",
                "[RowsCount] > 0");

            table.HasCheckConstraint(
                "CK_Halls_SeatsPerRow",
                "[SeatsPerRow] > 0");
        });

        builder.HasKey(h => h.Id);

        builder.Property(h => h.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(h => h.RowsCount)
            .IsRequired();

        builder.Property(h => h.SeatsPerRow)
            .IsRequired();

        builder.HasOne(h => h.Venue)
            .WithMany(v => v.Halls)
            .HasForeignKey(h => h.VenueId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(h => new { h.VenueId, h.Name })
            .IsUnique()
            .HasDatabaseName("UX_Halls_Venue_Name");
    }
}
