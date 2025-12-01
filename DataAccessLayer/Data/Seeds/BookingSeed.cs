using DataAccessLayer.Models.Bookings;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Data.Seeds
{
    public static class BookingSeed
    {
        public static DataBuilder GenerateBookingSeed(this EntityTypeBuilder entityBuilder)
        {
            var entities = new List<Booking>
            {
                new Booking
                {
                    Id = 1,
                    OrderDate = new DateOnly(2024, 05, 01),
                    StartTime = new TimeOnly(20, 0),
                    EndTime = new TimeOnly(21, 0),
                    UserId = 1,
                    TableId = 1
                },
                new Booking
                {
                    Id = 2,
                    OrderDate = new DateOnly(2024, 05, 02),
                    StartTime = new TimeOnly(20, 0),
                    EndTime = new TimeOnly(21, 0),
                    UserId = 1,
                    TableId = 2
                },
                new Booking
                {
                    Id = 3,
                    OrderDate = new DateOnly(2024, 05, 03),
                    StartTime = new TimeOnly(20, 0),
                    EndTime = new TimeOnly(21, 0),
                    UserId = 1,
                    TableId = 3
                },
                new Booking
                {
                    Id = 4,
                    OrderDate = new DateOnly(2024, 05, 04),
                    StartTime = new TimeOnly(20, 0),
                    EndTime = new TimeOnly(21, 0),
                    UserId = 1,
                    TableId = 4
                },
                new Booking
                {
                    Id = 5,
                    OrderDate = new DateOnly(2024, 05, 05),
                    StartTime = new TimeOnly(20, 0),
                    EndTime = new TimeOnly(21, 0),
                    UserId = 1,
                    TableId = 5
                }
            };

            return entityBuilder.HasData(entities);
        }
    }
}
