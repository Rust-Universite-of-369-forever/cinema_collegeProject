
using CinemaBooking.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Configurations;

public class BookingSeatConfiguration : IEntityTypeConfiguration<BookingSeat>
{
    public void Configure(EntityTypeBuilder<BookingSeat> builder)
    {
        builder.ToTable("BookingSeats");

        builder.HasKey(bs => bs.Id);

        builder.Property(bs => bs.ReleasedAt)
            .HasColumnType("datetime2(0)");

        builder.HasOne(bs => bs.Booking)
            .WithMany(b => b.BookingSeats)
            .HasForeignKey(bs => bs.BookingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(bs => bs.Session)
            .WithMany(s => s.BookingSeats)
            .HasForeignKey(bs => bs.SessionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(bs => bs.Seat)
            .WithMany(s => s.BookingSeats)
            .HasForeignKey(bs => bs.SeatId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(bs => new
        {
            bs.SessionId,
            bs.SeatId
        })
        .IsUnique()
        .HasFilter("[ReleasedAt] IS NULL")
        .HasDatabaseName("UX_BookingSeats_Active");
    }
}
