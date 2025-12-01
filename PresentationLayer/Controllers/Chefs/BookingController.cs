using BusinessLogicLayer.Interfaces.Services.BookingServices;
using BusinessLogicLayer.DTOs;
using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models.Bookings;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Controllers.Abstractions;
using System.Globalization;

namespace PresentationLayer.Controllers.Chefs
{
    public class BookingController(
        IBookingService bookingService) : GetController<Booking>(bookingService)
    {
        [HttpGet]
        public async Task<IActionResult> Index(int? year = null, int? week = null, string filterType = "today")
        {
            var currentYear = year ?? DateTime.Now.Year;
            var currentWeek = week ?? ISOWeek.GetWeekOfYear(DateTime.Today);
            
            var bookings = await GetFilteredBookingsAsync(filterType, currentYear, currentWeek);
            
            ViewData["FilterType"] = filterType;
            ViewData["CurrentDate"] = DateTime.Now.Date;
            ViewData["CurrentYear"] = currentYear;
            ViewData["CurrentWeek"] = currentWeek;
            ViewData["MaxWeek"] = ISOWeek.GetWeeksInYear(currentYear);
            
            return View(bookings);
        }

        [HttpGet]
        public override async Task<IActionResult> Details(int id)
        {
            var booking = await bookingService.GetByIdAsync(id);
            if (booking == null)
            {
                TempData["Error"] = "Booking not found!";
                return RedirectToAction(nameof(Index));
            }

            var bookingDetails = await bookingService.GetBookingDetailsAsync(id);
            ViewBag.Booking = booking;
            
            return View(bookingDetails);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateBookingDetailStatus(int bookingId, int dishId, BookingDetailStatusEnum status)
        {
            try
            {
                await bookingService.UpdateBookingDetailStatusByCompositeKeyAsync(bookingId, dishId, status);
                
                return Json(new { success = true, message = "Dish status updated successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error updating dish status: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetBookingsByFilter(string filterType, int? year = null, int? week = null)
        {
            var currentYear = year ?? DateTime.Now.Year;
            var currentWeek = week ?? ISOWeek.GetWeekOfYear(DateTime.Today);
            
            var bookings = await GetFilteredBookingsAsync(filterType, currentYear, currentWeek);
            return PartialView("_BookingList", bookings);
        }

        private async Task<List<Booking>> GetFilteredBookingsAsync(string filterType, int? year = null, int? week = null)
        {
            var allBookings = await bookingService.GetAllAsync();
            var now = DateTime.Now;
            var today = DateOnly.FromDateTime(now);
            var currentYear = year ?? now.Year;
            var currentWeek = week ?? ISOWeek.GetWeekOfYear(now);

            return filterType.ToLower() switch
            {
                "today" => allBookings
                    .Where(b => b.OrderDate == today)
                    .OrderBy(b => b.StartTime)
                    .ToList(),
                
                "week" => allBookings
                    .Where(b => IsInSpecificWeek(b.OrderDate, currentYear, currentWeek))
                    .OrderBy(b => b.OrderDate)
                    .ThenBy(b => b.StartTime)
                    .ToList(),
                
                "year" => allBookings
                    .Where(b => b.OrderDate.Year == currentYear)
                    .OrderBy(b => b.OrderDate)
                    .ThenBy(b => b.StartTime)
                    .ToList(),
                
                _ => allBookings
                    .OrderBy(b => b.OrderDate)
                    .ThenBy(b => b.StartTime)
                    .ToList()
            };
        }

        private static bool IsInSpecificWeek(DateOnly date, int year, int week)
        {
            var jan1 = new DateTime(year, 1, 1);
            var daysOffset = DayOfWeek.Monday - jan1.DayOfWeek;
            var firstMonday = jan1.AddDays(daysOffset);
            var weekStartDate = firstMonday.AddDays((week - 1) * 7);
            var weekEndDate = weekStartDate.AddDays(6);
            
            var dateTime = date.ToDateTime(TimeOnly.MinValue);
            
            return dateTime >= weekStartDate && dateTime <= weekEndDate;
        }
    }
}
