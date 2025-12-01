using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Interfaces.Base;
using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models.Bookings;

namespace BusinessLogicLayer.Interfaces.Services.BookingServices
{
    public interface IBookingService : ICrudService<Booking>
    {
        public Task<string> GetPaymentImagePathAsync(int id);
        public Task<bool> IsTableAvailableAsync(int tableId, DateOnly orderDate, TimeOnly startTime, TimeOnly? endTime, int? excludeBookingId);
        public Task<List<Booking>> GetConflictingBookingsAsync(int tableId, DateOnly orderDate, TimeOnly startTime, TimeOnly? endTime, int? excludeBookingId = null);
        public Task UpdateBookingStatusAsync(int id, BookingStatusEnum status);
        public Task AddOrUpdateBookingDetailAsync(int bookingId, BookingDetailDTO bookingDetail);
        public Task UpdateBookingDetailStatusAsync(int bookingId, int dishId, BookingDetailStatusEnum status);
        public Task UpdateBookingDetailStatusByCompositeKeyAsync(int bookingId, int dishId, BookingDetailStatusEnum status);
        public Task<List<BookingDetailDTO>> GetBookingDetailsAsync(int bookingId);
        public Task<bool> CanCancelBookingAsync(int bookingId);
        public Task UpdateBookingDetailQuantityAsync(int bookingId, int dishId, int newQuantity);
        public Task RemoveBookingDetailAsync(int bookingId, int dishId);
        public Task<Booking> GetBookingForInvoiceAsync(int id);
        public (bool IsValid, string ErrorMessage) ValidateBookingTime(DateOnly orderDate, TimeOnly startTime, TimeOnly? endTime);
        public bool IsValidStatusTransition(BookingStatusEnum currentStatus, BookingStatusEnum newStatus);
    }
}
