
using CinemaBooking.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Configurations;

public class VenueConfiguration : IEntityTypeConfiguration<Venue>
{
    public void Configure(EntityTypeBuilder<Venue> builder)
    {
        builder.ToTable("Venues");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(v => v.Address)
            .HasMaxLength(300);

        builder.Property(v => v.Description)
            .HasMaxLength(1000);
    }
}