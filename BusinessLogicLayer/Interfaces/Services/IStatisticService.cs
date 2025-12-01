using DataAccessLayer.Models.Bookings;

namespace BusinessLogicLayer.Interfaces.Services
{
    public interface IStatisticService
    {
        Task<int> GetTotalBookingsThisMonth();
        Task<int> GetTotalBookingDishesThisMonth();
        Task<double> GetTotalBookingRevenuesThisMonth();
        Task<int> GetTotalBlogsThisMonth();

        Task<List<int>> GetMonthlyBookings(int year);
        Task<List<int>> GetMonthlyBookingDishes(int year);
        Task<List<double>> GetMonthlyBookingRevenues(int year);
        Task<List<(int dishCount, string categoryName)>> GetBookingDishesByMonthSeparatedByCategory(int month, int year);

        Task<List<Booking>> GetRecentBookings();
    }
}