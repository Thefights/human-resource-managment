using BusinessLogicLayer.Interfaces.Services;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models;
using DataAccessLayer.Models.Bookings;
using DataAccessLayer.Models.Dishes;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogicLayer.Implements.Services
{
    public class StatisticService(IUnitOfWork _unitOfWork) : IStatisticService
    {
        private readonly IGenericRepository<Booking> _bookingRepository = _unitOfWork.Repository<Booking>();
        private readonly IGenericRepository<Blog> _blogRepository = _unitOfWork.Repository<Blog>();
        private readonly IGenericRepository<DishCategory> _dishCategoryRepository = _unitOfWork.Repository<DishCategory>();

        private readonly string[] _bookingIncludes = [nameof(Booking.BookingDetails)];
        private readonly string[] _dishCategoryIncludes = ["Dishes.BookingDetails.Booking"];
        private readonly int currentMonth = DateTime.Now.Month;
        private readonly int currentYear = DateTime.Now.Year;

        // Get total bookings, dishes, revenues, and blogs for the current month
        #region GetTotalForCurrentMonth
        public async Task<int> GetTotalBookingsThisMonth()
            => await _bookingRepository
                .CountAsync(b => b.OrderDate.Month == currentMonth && b.OrderDate.Year == currentYear);

        public async Task<int> GetTotalBookingDishesThisMonth()
        {
            var bookings = await _bookingRepository
                .GetAllAsync(
                b => b.OrderDate.Month == currentMonth && b.OrderDate.Year == currentYear,
                    _bookingIncludes);

            return bookings.Sum(b => b.GetTotalBookingQuantity());
        }

        public async Task<double> GetTotalBookingRevenuesThisMonth()
        {
            var bookings = await _bookingRepository
                .GetAllAsync(
                b => b.OrderDate.Month == currentMonth && b.OrderDate.Year == currentYear,
                    _bookingIncludes);

            return bookings.Sum(b => b.GetTotalBookingPrice());
        }

        public async Task<int> GetTotalBlogsThisMonth()
            => await _blogRepository.CountAsync(
                b => b.PublicationDate.Month == currentMonth
                    && b.PublicationDate.Year == currentYear);
        #endregion

        // Get monthly statistics
        #region GetMonthlyStatistics
        public async Task<List<int>> GetMonthlyBookings(int year)
        {
            List<int> monthlyBookings = new(12);

            for (int i = 1; i <= 12; i++)
            {
                var count = await _bookingRepository
                    .CountAsync(b => b.OrderDate.Month == i && b.OrderDate.Year == year);
                monthlyBookings.Add(count);
            }

            return monthlyBookings;
        }

        public async Task<List<int>> GetMonthlyBookingDishes(int year)
        {
            List<int> monthlyBookingDishes = new(12);
            for (int i = 1; i <= 12; i++)
            {
                var bookings = await _bookingRepository
                    .GetAllQueryable(_bookingIncludes)
                    .Where(b => b.OrderDate.Month == i && b.OrderDate.Year == year)
                    .ToListAsync();

                var count = bookings.Sum(b => b.GetTotalBookingQuantity());
                monthlyBookingDishes.Add(count);
            }
            return monthlyBookingDishes;
        }

        public async Task<List<double>> GetMonthlyBookingRevenues(int year)
        {
            List<double> monthlyBookingRevenues = new(12);
            for (int i = 1; i <= 12; i++)
            {
                var bookings = await _bookingRepository
                    .GetAllQueryable(_bookingIncludes)
                    .Where(b => b.OrderDate.Month == i && b.OrderDate.Year == year)
                    .ToListAsync();

                var totalRevenue = bookings.Sum(b => b.GetTotalBookingPrice());
                monthlyBookingRevenues.Add(totalRevenue);
            }
            return monthlyBookingRevenues;
        }

        public async Task<List<(int dishCount, string categoryName)>> GetBookingDishesByMonthSeparatedByCategory(int month, int year)
        {
            List<(int dishCount, string categoryName)> values = [];

            var dishCategories = await _dishCategoryRepository.GetAllAsync(includes: _dishCategoryIncludes);
            foreach (var category in dishCategories)
            {
                values.Add((
                    dishCount: category.Dishes
                        .SelectMany(d => d.BookingDetails)
                        .Where(bd => bd.Booking?.OrderDate.Month == month && bd.Booking.OrderDate.Year == year)
                        .Sum(bd => bd.Quantity),
                    categoryName: category.Name!));
            }

            return values;
        }
        #endregion

        // Get recent bookings
        public async Task<List<Booking>> GetRecentBookings()
            => await _bookingRepository
                .GetAllQueryable([.. _bookingIncludes, nameof(Booking.User), nameof(Booking.Table)])
                .OrderByDescending(b => b.OrderDate)
                .Take(10)
                .ToListAsync();
    }
}
