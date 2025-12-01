using BusinessLogicLayer.Commons;
using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Implements.Base;
using BusinessLogicLayer.Interfaces.Services.BookingServices;
using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models.Bookings;

namespace BusinessLogicLayer.Implements.Services.BookingServices
{
    public class BookingService(IUnitOfWork _unitOfWork, AppConfiguration _configuration)
        : CrudService<Booking>(_unitOfWork, ["BookingDetails.Dish", "User", "Table"]), IBookingService
    {
        public async Task<string> GetPaymentImagePathAsync(int id)
        {
            var booking = await GetByIdAsync(id);

            var bankId = _configuration.VietQrConfig.BankId;
            var accountNo = _configuration.VietQrConfig.AccountNo;
            var template = _configuration.VietQrConfig.Template;
            var amount = booking.GetTotalBookingPrice().ToString("F0");
            var description = $"{booking.Id} {DateTime.Now.ToLocalTime():yyyyMMdd HHmmss}";

            var urlTemplate = "https://img.vietqr.io/image/{0}-{1}-{2}.png?amount={3}&addInfo={4}";

            return string.Format(urlTemplate, bankId, accountNo, template, amount, description);
        }

        public async Task<bool> IsTableAvailableAsync(int tableId, DateOnly orderDate, TimeOnly startTime, TimeOnly? endTime, int? excludeBookingId)
        {
            if (orderDate < DateOnly.FromDateTime(DateTime.Now.Date))
                return false;

            if (orderDate == DateOnly.FromDateTime(DateTime.Now.Date))
            {
                var currentTime = TimeOnly.FromDateTime(DateTime.Now);
                if (startTime < currentTime.AddMinutes(-30))
                {
                    return false;
                }
            }

            var bookingEndTime = endTime ?? startTime.AddHours(24);

            if (endTime.HasValue && endTime.Value <= bookingEndTime)
                return false;

            var existingBookings = await _unitOfWork.Repository<Booking>()
                .GetAllAsync(b => b.TableId == tableId &&
                           b.OrderDate == orderDate &&
                           (b.BookingStatus == BookingStatusEnum.OnBoarding ||
                            b.BookingStatus == BookingStatusEnum.Confirmed) &&
                           (excludeBookingId == null || b.Id != excludeBookingId));

            foreach (var existingBooking in existingBookings)
            {
                var existingStartTime = existingBooking.StartTime;
                var existingEndTime = existingBooking.EndTime ?? existingBooking.StartTime.AddHours(2);

                if (startTime < existingEndTime && existingStartTime < bookingEndTime)
                {
                    return false;
                }
            }

            return true;
        }

        public async Task<List<Booking>> GetConflictingBookingsAsync(int tableId, DateOnly orderDate, TimeOnly startTime, TimeOnly? endTime, int? excludeBookingId = null)
        {
            if (tableId <= 0)
                throw new ArgumentException("Table ID must be greater than 0", nameof(tableId));

            var bookingEndTime = endTime ?? startTime.AddHours(24);

            if (endTime.HasValue && endTime.Value <= startTime)
                return new List<Booking>();

            var existingBookings = await _unitOfWork.Repository<Booking>()
                .GetAllAsync(b => b.TableId == tableId &&
                           b.OrderDate == orderDate &&
                           (b.BookingStatus == BookingStatusEnum.OnBoarding ||
                            b.BookingStatus == BookingStatusEnum.Confirmed) &&
                           (excludeBookingId == null || b.Id != excludeBookingId),
                           includes: ["User", "Table"]);

            var conflictingBookings = new List<Booking>();

            foreach (var existingBooking in existingBookings)
            {
                var existingStartTime = existingBooking.StartTime;

                var existingEndTime = existingBooking.EndTime ?? existingBooking.StartTime.AddHours(24);

                if (startTime < existingEndTime && existingStartTime < bookingEndTime)
                {
                    conflictingBookings.Add(existingBooking);
                }
            }

            return conflictingBookings;
        }

        public async Task UpdateBookingStatusAsync(int id, BookingStatusEnum status)
        {
            var booking = await GetByIdAsync(id);
            booking.BookingStatus = status;
            if (booking.BookingStatus == BookingStatusEnum.Completed)
            {
                booking.EndTime = TimeOnly.FromDateTime(DateTime.Now);
            }
            _unitOfWork.Repository<Booking>().Update(booking);
            await _unitOfWork.SaveChangeAsync();
        }

        public bool IsValidStatusTransition(BookingStatusEnum currentStatus, BookingStatusEnum newStatus)
        {
            return currentStatus switch
            {
                BookingStatusEnum.OnBoarding => newStatus == BookingStatusEnum.Confirmed || newStatus == BookingStatusEnum.Cancelled,
                BookingStatusEnum.Confirmed => newStatus == BookingStatusEnum.Completed || newStatus == BookingStatusEnum.Cancelled,
                BookingStatusEnum.Cancelled => false,
                BookingStatusEnum.Completed => false,
                _ => false
            };
        }

        public async Task AddOrUpdateBookingDetailAsync(int bookingId, BookingDetailDTO bookingDetailDto)
        {
            var existingDetail = await _unitOfWork.Repository<BookingDetail>()
                .GetByConditionAsync(bd => bd.BookingId == bookingId && bd.DishId == bookingDetailDto.DishId);

            if (existingDetail != null)
            {
                existingDetail.Quantity += bookingDetailDto.Quantity;
                _unitOfWork.Repository<BookingDetail>().Update(existingDetail);
            }
            else
            {
                var bookingDetail = new BookingDetail
                {
                    BookingId = bookingId,
                    DishId = bookingDetailDto.DishId,
                    Quantity = bookingDetailDto.Quantity,
                    UnitPrice = bookingDetailDto.UnitPrice,
                    BookingDetailStatus = bookingDetailDto.Status
                };
                await _unitOfWork.Repository<BookingDetail>().AddAsync(bookingDetail);
            }

            await _unitOfWork.SaveChangeAsync();
        }

        public async Task UpdateBookingDetailStatusAsync(int bookingId, int dishId, BookingDetailStatusEnum status)
        {
            var bookingDetails = await _unitOfWork.Repository<BookingDetail>()
                .GetAllAsync(bd => bd.BookingId == bookingId && bd.DishId == dishId);

            if (bookingDetails.Any())
            {
                var detailToUpdate = bookingDetails.FirstOrDefault();
                if (detailToUpdate != null)
                {
                    detailToUpdate.BookingDetailStatus = status;
                    _unitOfWork.Repository<BookingDetail>().Update(detailToUpdate);
                    await _unitOfWork.SaveChangeAsync();
                }
            }
        }

        public async Task UpdateBookingDetailStatusByCompositeKeyAsync(int bookingId, int dishId, BookingDetailStatusEnum status)
        {
            var bookingDetail = await _unitOfWork.Repository<BookingDetail>()
                .GetByConditionAsync(bd => bd.BookingId == bookingId && bd.DishId == dishId);

            if (bookingDetail != null)
            {
                bookingDetail.BookingDetailStatus = status;
                _unitOfWork.Repository<BookingDetail>().Update(bookingDetail);
                await _unitOfWork.SaveChangeAsync();
            }
        }

        public async Task<List<BookingDetailDTO>> GetBookingDetailsAsync(int bookingId)
        {
            var bookingDetails = await _unitOfWork.Repository<BookingDetail>()
                .GetAllAsync(bd => bd.BookingId == bookingId, includes: ["Dish"]);

            return bookingDetails.Select((bd, index) => new BookingDetailDTO
            {
                Id = index + 1,
                BookingId = bd.BookingId,
                DishId = bd.DishId,
                DishName = bd.Dish?.Name,
                DishImage = bd.Dish?.Image,
                Quantity = bd.Quantity,
                UnitPrice = bd.UnitPrice,
                Status = bd.BookingDetailStatus
            }).ToList();
        }

        public async Task<bool> CanCancelBookingAsync(int bookingId)
        {
            var booking = await GetByIdAsync(bookingId);
            return booking.BookingStatus == BookingStatusEnum.OnBoarding || booking.BookingStatus == BookingStatusEnum.Confirmed;
        }

        public async Task UpdateBookingDetailQuantityAsync(int bookingId, int dishId, int newQuantity)
        {
            var bookingDetail = await _unitOfWork.Repository<BookingDetail>()
                .GetByConditionAsync(bd => bd.BookingId == bookingId && bd.DishId == dishId);

            if (bookingDetail != null)
            {
                if (newQuantity <= 0)
                {
                    _unitOfWork.Repository<BookingDetail>().Remove(bookingDetail);
                }
                else
                {
                    bookingDetail.Quantity = newQuantity;
                    _unitOfWork.Repository<BookingDetail>().Update(bookingDetail);
                }
                await _unitOfWork.SaveChangeAsync();
            }
        }

        public async Task RemoveBookingDetailAsync(int bookingId, int dishId)
        {
            var bookingDetail = await _unitOfWork.Repository<BookingDetail>()
                .GetByConditionAsync(bd => bd.BookingId == bookingId && bd.DishId == dishId);

            if (bookingDetail != null)
            {
                _unitOfWork.Repository<BookingDetail>().Remove(bookingDetail);
                await _unitOfWork.SaveChangeAsync();
            }
        }

        public (bool IsValid, string ErrorMessage) ValidateBookingTime(DateOnly orderDate, TimeOnly startTime, TimeOnly? endTime)
        {
            if (orderDate < DateOnly.FromDateTime(DateTime.Now.Date))
            {
                return (false, "Booking date cannot be in the past.");
            }

            if (orderDate == DateOnly.FromDateTime(DateTime.Now.Date))
            {
                var currentTime = TimeOnly.FromDateTime(DateTime.Now);

                if (startTime < currentTime.AddMinutes(-30))
                {
                    return (false, $"Start time cannot be more than 30 minutes in the past. Current time: {currentTime:HH:mm}, Start time: {startTime:HH:mm}, Minimum allowed: {currentTime.AddMinutes(-30):HH:mm}");
                }

            }

            if (endTime.HasValue)
            {
                if (endTime.Value <= startTime)
                {
                    return (false, "End time must be after start time.");
                }

                var duration = endTime.Value - startTime;
                if (duration > TimeSpan.FromHours(8))
                {
                    return (false, "Booking duration cannot exceed 8 hours.");
                }
            }
            else
            {
                var estimatedEndTime = startTime.AddHours(2);
                if (estimatedEndTime > new TimeOnly(23, 59))
                {
                    return (false, "Booking would extend beyond restaurant closing time. Please specify an end time.");
                }
            }

            //var openingTime = new TimeOnly(7, 0);
            //var closingTime = new TimeOnly(23, 0);

            //if (startTime < openingTime || startTime >= closingTime)
            //{
            //    return (false, $"Booking start time must be between {openingTime:HH:mm} and {closingTime:HH:mm}.");
            //}

            //if (endTime.HasValue && (endTime.Value <= openingTime || endTime.Value > new TimeOnly(23, 59)))
            //{
            //    return (false, $"Booking end time must be between {openingTime:HH:mm} and 23:59.");
            //}

            return (true, string.Empty);
        }

        public async Task<Booking> GetBookingForInvoiceAsync(int id)
        {
            var booking = await _unitOfWork.Repository<Booking>()
                .GetByIdAsync(id, includes: ["BookingDetails.Dish", "User", "Table"]);

            if (booking == null)
                throw new ArgumentException($"Booking with ID {id} not found", nameof(id));

            return booking;
        }
    }
}
