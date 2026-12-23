using CinemaBooking.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Data;

public class CinemaDbContext : DbContext
{
    public CinemaDbContext(DbContextOptions<CinemaDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Venue> Venues => Set<Venue>();

    public DbSet<Event> Events => Set<Event>();

    public DbSet<Hall> Halls => Set<Hall>();

    public DbSet<Seat> Seats => Set<Seat>();

    public DbSet<Session> Sessions => Set<Session>();

    public DbSet<Booking> Bookings => Set<Booking>();

    public DbSet<BookingSeat> BookingSeats => Set<BookingSeat>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Event>()
            .HasIndex(e => e.TmdbId)
            .IsUnique()
            .HasFilter("[TmdbId] IS NOT NULL");

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.CancelledByUser)
            .WithMany(u => u.CancelledBookings)
            .HasForeignKey(b => b.CancelledBy)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<BookingSeat>()
            .ToTable(tb => tb.UseSqlOutputClause(false));
    }

}