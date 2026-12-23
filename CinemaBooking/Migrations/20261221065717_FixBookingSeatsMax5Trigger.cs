using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CinemaBooking.Migrations
{
    public partial class FixBookingSeatsMax5Trigger : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER TRIGGER TR_BookingSeats_Max5
                ON BookingSeats
                AFTER INSERT
                AS
                BEGIN
                    SET NOCOUNT ON;

                    IF EXISTS (
                        SELECT 1
                        FROM BookingSeats bs
                        INNER JOIN inserted i
                            ON bs.BookingId = i.BookingId
                        GROUP BY bs.BookingId
                        HAVING COUNT(*) > 5
                    )
                    BEGIN
                        THROW 50001,
                            'One booking cannot contain more than 5 seats.',
                            1;
                    END
                END;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DROP TRIGGER IF EXISTS TR_BookingSeats_Max5;
            ");
        }
    }
}