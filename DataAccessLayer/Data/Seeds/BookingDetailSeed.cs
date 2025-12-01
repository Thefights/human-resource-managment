using DataAccessLayer.Models.Bookings;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Data.Seeds
{
    public static class BookingDetailSeed
    {
        public static DataBuilder GenerateBookingDetailSeed(this EntityTypeBuilder entityBuilder)
        {
            var entities = new List<BookingDetail>
            {
                new BookingDetail
                {
                    BookingId = 1,
                    DishId = 1,
                    Quantity = 2,
                    UnitPrice = 50.0,
                },
                new BookingDetail
                {
                    BookingId = 2,
                    DishId = 2,
                    Quantity = 1,
                    UnitPrice = 80.0,
                },
                new BookingDetail
                {
                    BookingId = 3,
                    DishId = 3,
                    Quantity = 3,
                    UnitPrice = 40.0,
                },
                new BookingDetail
                {
                    BookingId = 4,
                    DishId = 4,
                    Quantity = 1,
                    UnitPrice = 65.0,
                },
                new BookingDetail
                {
                    BookingId = 5,
                    DishId = 5,
                    Quantity = 2,
                    UnitPrice = 50.0,
                }
            };

            return entityBuilder.HasData(entities);
        }
    }
}
