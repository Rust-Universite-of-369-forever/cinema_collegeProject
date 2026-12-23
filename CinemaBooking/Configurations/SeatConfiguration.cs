
using CinemaBooking.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Configurations;

public class SeatConfiguration : IEntityTypeConfiguration<Seat>
{
    public void Configure(EntityTypeBuilder<Seat> builder)
    {
        builder.ToTable("Seats", table =>
        {
            table.HasCheckConstraint(
                "CK_Seats_RowNumber",
                "[RowNumber] > 0");

            table.HasCheckConstraint(
                "CK_Seats_SeatNumber",
                "[SeatNumber] > 0");
        });

        builder.HasKey(s => s.Id);

        builder.Property(s => s.RowNumber)
            .IsRequired();

        builder.Property(s => s.SeatNumber)
            .IsRequired();

        builder.Property(s => s.SeatLabel)
            .HasMaxLength(10);

        builder.HasOne(s => s.Hall)
            .WithMany(h => h.Seats)
            .HasForeignKey(s => s.HallId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(s => new
        {
            s.HallId,
            s.RowNumber,
            s.SeatNumber
        })
        .IsUnique()
        .HasDatabaseName("UQ_Seats_Hall_Row_Seat");
    }
}
