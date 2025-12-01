using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;
using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models.Users;

namespace DataAccessLayer.Models.Bookings
{
    public class Booking : BaseEntity
    {
        public DateOnly OrderDate { get; set; }

        [MessageRequired]
        public TimeOnly StartTime { get; set; }

        public TimeOnly? EndTime { get; set; }

        public BookingStatusEnum BookingStatus { get; set; } = BookingStatusEnum.OnBoarding;

        [MessageRequired]
        public int UserId { get; set; }

        [MessageRequired]
        public int TableId { get; set; }

        public virtual User? User { get; set; }
        public virtual Table? Table { get; set; }
        public virtual ICollection<BookingDetail> BookingDetails { get; set; } = [];

        public int GetTotalBookingQuantity() => BookingDetails.Sum(bd => bd.Quantity);
        public double GetTotalBookingPrice() => BookingDetails.Sum(bd => bd.GetTotalPrice());
    }
}