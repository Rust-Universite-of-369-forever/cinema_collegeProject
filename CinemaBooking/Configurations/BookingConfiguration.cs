
using CinemaBooking.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("Bookings", table =>
        {
            table.HasCheckConstraint(
                "CK_Bookings_Status_CancelledAt",
                "([Status] = 'Active' AND [CancelledAt] IS NULL) OR " +
                "([Status] = 'Cancelled' AND [CancelledAt] IS NOT NULL)");
        });

        builder.HasKey(b => b.Id);

        builder.Property(b => b.BookingCode)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(b => b.CustomerName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(b => b.Email)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(b => b.Phone)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(b => b.CreatedAt)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(b => b.Status)
            .HasMaxLength(20)
            .HasDefaultValue("Active")
            .IsRequired();

        builder.Property(b => b.CancelledAt)
            .HasColumnType("datetime2(0)");

        builder.Property(b => b.CancelledBy)
            .IsRequired(false);

        builder.HasOne(b => b.CancelledByUser)
            .WithMany(u => u.CancelledBookings)
            .HasForeignKey(b => b.CancelledBy)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(b => b.BookingCode)
            .IsUnique()
            .HasDatabaseName("UQ_Bookings_BookingCode");

        builder.HasIndex(b => b.Status);
        builder.HasIndex(b => b.CreatedAt);
    }
}
