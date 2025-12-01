
using DataAccessLayer.Commons.EntityAnnotations;
using DataAccessLayer.Commons.Enums;

namespace BusinessLogicLayer.DTOs
{
    public class CreateBookingDTO
    {
        [MessageRequired]
        public DateOnly OrderDate { get; set; }

        [MessageRequired]
        public TimeOnly StartTime { get; set; }

        public TimeOnly? EndTime { get; set; }

        [MessageRequired]
        public int UserId { get; set; }

        [MessageRequired]
        public int TableId { get; set; }

        public BookingStatusEnum BookingStatus { get; set; } = BookingStatusEnum.OnBoarding;

        public List<BookingDetailDTO>? BookingDetails { get; set; }
    }
}
