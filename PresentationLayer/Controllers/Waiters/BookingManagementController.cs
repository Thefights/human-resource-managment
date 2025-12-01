using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Interfaces.Services;
using BusinessLogicLayer.Interfaces.Services.BookingServices;
using BusinessLogicLayer.Interfaces.Services.DishIngredientServices;
using BusinessLogicLayer.Interfaces.Services.UserServices;
using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models.Bookings;
using DataAccessLayer.Models.Dishes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PresentationLayer.Controllers.Abstractions;
using System.Globalization;

namespace PresentationLayer.Controllers.Waiters
{
    public class BookingManagementController(
        IBookingService _bookingService,
        ITableService _tableService,
        IUserService _userService,
        IDishService _dishService,
        IDishCategoryService _dishCategoryService,
        ICurrentUserService _currentUserService) : CrudController<Booking>(_bookingService)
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
        public async Task<IActionResult> GetBookingsByFilter(string filterType, int? year = null, int? week = null)
        {
            var currentYear = year ?? DateTime.Now.Year;
            var currentWeek = week ?? ISOWeek.GetWeekOfYear(DateTime.Today);

            var bookings = await GetFilteredBookingsAsync(filterType, currentYear, currentWeek);
            return PartialView("_BookingList", bookings);
        }

        [HttpPost]
        public async Task<IActionResult> MarkAllDishesStatus(int bookingId, BookingDetailStatusEnum status)
        {
            try
            {
                var bookingDetails = await _bookingService.GetBookingDetailsAsync(bookingId);

                foreach (var detail in bookingDetails)
                {
                    if (detail.Status != BookingDetailStatusEnum.Served)
                    {
                        await _bookingService.UpdateBookingDetailStatusByCompositeKeyAsync(bookingId, detail.DishId, status);
                    }
                }

                TempData["Success"] = "All dishes status updated successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error updating dishes status: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<List<Booking>> GetFilteredBookingsAsync(string filterType, int? year = null, int? week = null)
        {
            var allBookings = await _bookingService.GetAllAsync();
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
        public override async Task<IActionResult> GetCreate()
        {
            await SetViewDataForCreateBookingAsync();
            var entity = new CreateBookingDTO
            {
                OrderDate = DateOnly.FromDateTime(DateTime.Now),
                StartTime = TimeOnly.FromDateTime(DateTime.Now)
            };
            return View(viewCreateName, entity);
        }

        [HttpPost]
        public async Task<IActionResult> CreateWithDto(CreateBookingDTO entity)
        {
            if (entity.UserId == 0)
                entity.UserId = _currentUserService.UserId;
            entity.BookingStatus = BookingStatusEnum.OnBoarding;

            if (entity.BookingDetails != null)
            {
                for (int i = 0; i < entity.BookingDetails.Count; i++)
                {
                    ModelState.Remove($"BookingDetails[{i}].DishName");
                    ModelState.Remove($"BookingDetails[{i}].UnitPrice");
                }
            }

            var timeValidation = _bookingService.ValidateBookingTime(entity.OrderDate, entity.StartTime, entity.EndTime);
            if (!timeValidation.IsValid)
            {
                ModelState.AddModelError("", timeValidation.ErrorMessage);
                await SetViewDataForCreateBookingAsync();
                return View(viewCreateName, entity);
            }

            if (entity.BookingDetails != null && entity.BookingDetails.Any())
            {
                for (int i = 0; i < entity.BookingDetails.Count; i++)
                {
                    var detail = entity.BookingDetails[i];
                    var dish = await _dishService.GetByIdAsync(detail.DishId);

                    if (dish == null)
                    {
                        ModelState.AddModelError($"BookingDetails[{i}].DishId", "Selected dish is not valid.");
                        continue;
                    }

                    detail.UnitPrice = dish.Price;
                    detail.DishName = dish.Name;

                    if (detail.Quantity <= 0)
                    {
                        ModelState.AddModelError($"BookingDetails[{i}].Quantity", "Quantity must be greater than 0.");
                    }
                }
            }

            if (!await _bookingService.IsTableAvailableAsync(entity.TableId, entity.OrderDate, entity.StartTime, entity.EndTime, null))
            {
                var conflictingBookings = await _bookingService.GetConflictingBookingsAsync(entity.TableId, entity.OrderDate, entity.StartTime, entity.EndTime);
                var endTimeDisplay = entity.EndTime?.ToString("HH:mm") ?? entity.StartTime.AddHours(2).ToString("HH:mm");

                if (conflictingBookings.Any())
                {
                    var conflictDetails = string.Join(", ", conflictingBookings.Select(b =>
                        $"{b.StartTime:HH:mm}-{(b.EndTime?.ToString("HH:mm") ?? b.StartTime.AddHours(2).ToString("HH:mm"))} ({b.User?.Name ?? "Unknown"})"));
                    ModelState.AddModelError("", $"Table is not available from {entity.StartTime:HH:mm} to {endTimeDisplay}. Conflicting bookings: {conflictDetails}");
                }
                else
                {
                    ModelState.AddModelError("", "Selected table is not available for the chosen date and time.");
                }
            }

            if (!ModelState.IsValid)
            {
                await SetViewDataForCreateBookingAsync();
                return View(viewCreateName, entity);
            }

            var bookingEntity = new Booking
            {
                UserId = entity.UserId,
                TableId = entity.TableId,
                OrderDate = entity.OrderDate,
                StartTime = entity.StartTime,
                EndTime = entity.EndTime,
                BookingStatus = entity.BookingStatus,
                BookingDetails = entity.BookingDetails?.Select(d => new BookingDetail
                {
                    DishId = d.DishId,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice,
                    BookingDetailStatus = BookingDetailStatusEnum.Ordered
                }).ToList() ?? new List<BookingDetail>()
            };

            return await base.PostCreate(bookingEntity);
        }

        public async Task<IActionResult> BookingDetails(int id)
        {
            var booking = await _bookingService.GetByIdAsync(id);
            if (booking == null)
            {
                TempData["Error"] = "Booking not found!";
                return RedirectToAction(nameof(Index));
            }

            var bookingDetails = await _bookingService.GetBookingDetailsAsync(id);

            ViewBag.Booking = booking;

            var dishes = await _dishService.GetAllAsync();
            ViewBag.Dishes = new SelectList(dishes ?? new List<Dish>(), "Id", "Name");

            return View("Details", bookingDetails);
        }

        [HttpPost]
        public async Task<IActionResult> AddBookingDetail(int bookingId, int dishId, int quantity)
        {
            var booking = await _bookingService.GetByIdAsync(bookingId);

            if (booking.BookingStatus != BookingStatusEnum.OnBoarding &&
                booking.BookingStatus != BookingStatusEnum.Confirmed)
            {
                TempData["Error"] = "Can only add dishes when booking is OnBoarding or Confirmed!";
                return RedirectToAction(nameof(BookingDetails), new { id = bookingId });
            }

            var dish = await _dishService.GetByIdAsync(dishId);
            if (dish == null)
            {
                TempData["Error"] = "Selected dish not found!";
                return RedirectToAction(nameof(BookingDetails), new { id = bookingId });
            }

            var bookingDetail = new BookingDetailDTO
            {
                BookingId = bookingId,
                DishId = dishId,
                Quantity = quantity,
                UnitPrice = dish.Price,
                Status = BookingDetailStatusEnum.Ordered
            };

            try
            {
                var existingDetails = await _bookingService.GetBookingDetailsAsync(bookingId);
                bool dishExists = existingDetails.Any(bd => bd.DishId == dishId);

                await _bookingService.AddOrUpdateBookingDetailAsync(bookingId, bookingDetail);

                if (dishExists)
                {
                    TempData["Success"] = $"Quantity of {dish.Name} increased by {quantity}!";
                }
                else
                {
                    TempData["Success"] = $"{dish.Name} added to booking with quantity {quantity}!";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Failed to add dish: " + ex.Message;
            }

            return RedirectToAction(nameof(BookingDetails), new { id = bookingId });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, BookingStatusEnum status)
        {
            if (status == BookingStatusEnum.Cancelled)
            {
                var canCancel = await _bookingService.CanCancelBookingAsync(id);

                if (!canCancel)
                {
                    TempData["Error"] = "Cannot cancel booking at this stage. Booking can only be cancelled when OnBoarding or Confirmed.";
                    return RedirectToAction(nameof(Index));
                }
            }

            var booking = await _bookingService.GetByIdAsync(id);

            if (!_bookingService.IsValidStatusTransition(booking.BookingStatus, status))
            {
                TempData["Error"] = "Invalid status transition!";
                return RedirectToAction(nameof(Index));
            }

            await _bookingService.UpdateBookingStatusAsync(id, status);

            string statusMessage = status switch
            {
                BookingStatusEnum.Confirmed => "Booking confirmed and table reserved!",
                BookingStatusEnum.Cancelled => "Booking cancelled!",
                BookingStatusEnum.Completed => "Booking completed!",
                _ => "Booking status updated!"
            };

            TempData["Success"] = statusMessage;
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Pay(int id)
        {
            string paymentImage = await _bookingService.GetPaymentImagePathAsync(id);
            var paymentDTO = new GetBookingPaymentDTO
            {
                Id = id,
                PaymentImage = paymentImage
            };

            return View(paymentDTO);
        }

        [HttpGet]
        public async Task<IActionResult> CheckTableAvailability(int tableId, DateOnly orderDate, TimeOnly startTime, TimeOnly? endTime = null, int? excludeBookingId = null)
        {
            var timeValidation = _bookingService.ValidateBookingTime(orderDate, startTime, endTime);
            if (!timeValidation.IsValid)
            {
                return Json(new
                {
                    available = false,
                    error = timeValidation.ErrorMessage,
                    conflicts = new List<object>(),
                    requestedTime = $"{startTime:HH:mm} - {endTime?.ToString("HH:mm") ?? startTime.AddHours(2).ToString("HH:mm")}",
                    step = "TIME_VALIDATION_FAILED",
                });
            }

            var available = await _bookingService.IsTableAvailableAsync(tableId, orderDate, startTime, endTime, excludeBookingId);

            if (!available)
            {
                var conflictingBookings = await _bookingService.GetConflictingBookingsAsync(tableId, orderDate, startTime, endTime, excludeBookingId);
                var endTimeDisplay = endTime?.ToString("HH:mm") ?? startTime.AddHours(2).ToString("HH:mm") + " (estimated)";

                var conflictDetails = conflictingBookings.Select(b => new
                {
                    id = b.Id,
                    startTime = b.StartTime.ToString("HH:mm"),
                    endTime = b.EndTime?.ToString("HH:mm") ?? b.StartTime.AddHours(2).ToString("HH:mm"),
                    customerName = b.User?.Name ?? "Unknown",
                    status = b.BookingStatus.ToString()
                }).ToList();

                return Json(new
                {
                    available = false,
                    conflicts = conflictDetails,
                    requestedTime = $"{startTime:HH:mm} - {endTimeDisplay}",
                    step = "TABLE_AVAILABILITY_FAILED",
                });
            }

            return Json(new
            {
                available = true,
                step = "SUCCESS",
            });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateBookingDetailQuantity(int bookingId, int dishId, int newQuantity, int? bookingDetailId = null)
        {
            var booking = await _bookingService.GetByIdAsync(bookingId);
            if (booking == null)
            {
                TempData["Error"] = "Booking not found!";
                return RedirectToAction(nameof(Index));
            }

            if (booking.BookingStatus != BookingStatusEnum.OnBoarding &&
                booking.BookingStatus != BookingStatusEnum.Confirmed)
            {
                TempData["Error"] = "Cannot modify dishes after booking is completed or cancelled!";
                return RedirectToAction(nameof(BookingDetails), new { id = bookingId });
            }

            if (newQuantity <= 0)
            {
                TempData["Error"] = "Quantity must be greater than 0!";
                return RedirectToAction(nameof(BookingDetails), new { id = bookingId });
            }

            if (bookingDetailId.HasValue)
            {
                await _bookingService.UpdateBookingDetailQuantityAsync(bookingId, dishId, newQuantity);
            }
            else
            {
                await _bookingService.UpdateBookingDetailQuantityAsync(bookingId, dishId, newQuantity);
            }

            TempData["Success"] = "Dish quantity updated successfully!";
            return RedirectToAction(nameof(BookingDetails), new { id = bookingId });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveBookingDetail(int bookingId, int dishId)
        {
            var booking = await _bookingService.GetByIdAsync(bookingId);
            if (booking == null)
            {
                TempData["Error"] = "Booking not found!";
                return RedirectToAction(nameof(Index));
            }

            if (booking.BookingStatus != BookingStatusEnum.OnBoarding &&
                booking.BookingStatus != BookingStatusEnum.Confirmed)
            {
                TempData["Error"] = "Cannot remove dishes after booking is completed or cancelled!";
                return RedirectToAction(nameof(BookingDetails), new { id = bookingId });
            }

            await _bookingService.RemoveBookingDetailAsync(bookingId, dishId);
            TempData["Success"] = "Dish removed successfully!";
            return RedirectToAction(nameof(BookingDetails), new { id = bookingId });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateBookingDetailStatusByCompositeKey(int bookingId, int dishId, BookingDetailStatusEnum status)
        {
            try
            {
                await _bookingService.UpdateBookingDetailStatusByCompositeKeyAsync(bookingId, dishId, status);
                return Json(new { success = true, message = "Status updated successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        protected override async Task SetViewDataForCreateAsync(Booking? entity = null)
        {
            var tables = await _tableService.GetAllAsync();

            ViewBag.Tables = new SelectList(tables, "Id", "Number", entity?.TableId);

            var bookingStatuses = Enum.GetValues(typeof(BookingStatusEnum))
                .Cast<BookingStatusEnum>()
                .Select(e => new { Value = (int)e, Text = e.ToString() });
            ViewBag.BookingStatuses = new SelectList(bookingStatuses, "Value", "Text", (int)(entity?.BookingStatus ?? BookingStatusEnum.OnBoarding));
        }

        protected override async Task SetViewDataForUpdateAsync(Booking? entity = null)
        {
            var tables = await _tableService.GetAllAsync();
            var bookingStatuses = Enum.GetValues(typeof(BookingStatusEnum))
                .Cast<BookingStatusEnum>()
                .Select(e => new { Value = (int)e, Text = e.ToString() });

            ViewBag.Tables = new SelectList(tables, "Id", "Number", entity?.TableId);
            ViewBag.BookingStatuses = new SelectList(bookingStatuses, "Value", "Text", (int)(entity?.BookingStatus ?? BookingStatusEnum.OnBoarding));
        }

        private async Task SetViewDataForCreateBookingAsync()
        {
            var users = await _userService.GetAllAsync();
            var tables = await _tableService.GetAllAsync();
            var dishes = await _dishService.GetAllAsync();
            var categories = await _dishCategoryService.GetAllAsync();

            ViewBag.Users = new SelectList(users, "Id", "Name");
            ViewBag.Tables = new SelectList(tables, "Id", "Number");
            ViewBag.Dishes = new SelectList(dishes, "Id", "Name");

            if (dishes != null)
            {
                ViewBag.DishesForJs = dishes.Select(d => new
                {
                    Value = d.Id,
                    Text = d.Name,
                    Price = d.Price,
                    Image = d.Image,
                    Description = d.Description,
                    CategoryId = d.DishCategoryId,
                    CategoryName = d.DishCategory?.Name ?? "Unknown"
                }).ToList();
            }
            else
            {
                ViewBag.DishesForJs = new List<object>();
            }

            if (categories != null)
            {
                ViewBag.CategoriesForJs = categories.Select(c => new
                {
                    Value = c.Id,
                    Text = c.Name
                }).ToList();
            }
            else
            {
                ViewBag.CategoriesForJs = new List<object>();
            }
        }

        [HttpGet]
        public async Task<IActionResult> PrintInvoice(int id)
        {
            try
            {
                var booking = await _bookingService.GetBookingForInvoiceAsync(id);

                if (booking.BookingStatus != BookingStatusEnum.Completed)
                {
                    TempData["Error"] = "Invoice can only be printed for completed bookings!";
                    return RedirectToAction(nameof(BookingDetails), new { id });
                }

                var bookingDetails = await _bookingService.GetBookingDetailsAsync(id);
                ViewBag.Booking = booking;

                return View("Invoice", bookingDetails);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error generating invoice: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost("[controller]/CheckTableAvailability")]
        public async Task<IActionResult> CheckTableAvailability([FromBody] TableAvailabilityRequestDTO request)
        {
            try
            {
                var isAvailable = await _bookingService.IsTableAvailableAsync(
                    request.TableId,
                    request.OrderDate,
                    request.StartTime,
                    request.EndTime,
                    null);

                var conflictingBookings = new List<object>();

                if (!isAvailable)
                {
                    var conflicts = await _bookingService.GetConflictingBookingsAsync(
                        request.TableId,
                        request.OrderDate,
                        request.StartTime,
                        request.EndTime);

                    conflictingBookings = conflicts.Select(b => new
                    {
                        Id = b.Id,
                        StartTime = b.StartTime.ToString("HH:mm"),
                        EndTime = b.EndTime?.ToString("HH:mm") ?? b.StartTime.AddHours(2).ToString("HH:mm"),
                        Status = b.BookingStatus.ToString(),
                        Customer = b.User?.Name ?? "Unknown"
                    }).ToList<object>();
                }

                return Json(new
                {
                    isAvailable,
                    conflictingBookings,
                    message = isAvailable ? "Table is available" : "Table is not available"
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    isAvailable = false,
                    error = ex.Message,
                    message = "Error checking table availability"
                });
            }
        }
    }
}
