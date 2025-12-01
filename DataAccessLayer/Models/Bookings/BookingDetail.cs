using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;
using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models.Dishes;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models.Bookings
{
    [PrimaryKey(nameof(BookingId), nameof(DishId))]
    public class BookingDetail : Entity
    {
        [MessageRequired]
        public int BookingId { get; set; }
        public virtual Booking? Booking { get; set; }

        [MessageRequired]
        public int DishId { get; set; }
        public virtual Dish? Dish { get; set; }

        public BookingDetailStatusEnum BookingDetailStatus { get; set; } = BookingDetailStatusEnum.InCooking;

        [NumberMustBeEqualOrGreaterThan(1)]
        public int Quantity { get; set; }

        [NumberPositive]
        public double UnitPrice { get; set; }

        public double GetTotalPrice() => UnitPrice * Quantity;
    }
}