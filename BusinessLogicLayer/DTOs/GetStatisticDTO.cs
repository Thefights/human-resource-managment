using DataAccessLayer.Models.Bookings;

namespace BusinessLogicLayer.DTOs
{
    public class GetStatisticDTO
    {
        public int TotalBookingsThisMonth { get; set; }
        public int TotalBookingDishesThisMonth { get; set; }
        public double TotalBookingRevenuesThisMonth { get; set; }
        public int TotalBlogsThisMonth { get; set; }

        public List<int> MonthlyBookings { get; set; } = [];
        public List<int> MonthlyBookingDishes { get; set; } = [];
        public List<double> MonthlyBookingRevenues { get; set; } = [];
        public List<(int dishCount, string categoryName)> BookingDishesByMonthSeparatedByCategory { get; set; } = [];

        public List<Booking> RecentBookings { get; set; } = [];
    }
}
