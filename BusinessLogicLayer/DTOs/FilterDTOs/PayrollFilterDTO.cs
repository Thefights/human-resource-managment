using BusinessLogicLayer.Commons.Filters;

namespace BusinessLogicLayer.DTOs.FilterDTOs
{
    public class PayrollFilterDTO : FilterDTO
    {
        [FilterField(FilterOperationEnum.Contains)]
        public string? RefNumber { get; set; }

        [FilterField(FilterOperationEnum.GreaterThanOrEqual)]
        public DateOnly? DateFrom => GetDateRange().dateFrom;

        [FilterField(FilterOperationEnum.LessThanOrEqual)]
        public DateOnly? DateTo => GetDateRange().dateTo;

        public string? MonthYear { get; set; }

        private (DateOnly dateFrom, DateOnly dateTo) GetDateRange()
        {
            if (string.IsNullOrWhiteSpace(MonthYear) || !DateOnly.TryParseExact(MonthYear + "/01", "yyyy/MM/dd", out var startOfMonth))
            {
                return (default, default);
            }

            var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);
            return (startOfMonth, endOfMonth);
        }
    }
}