using DataAccessLayer.Commons.EntityAnnotations;
using DataAccessLayer.Commons.Enums;

namespace BusinessLogicLayer.DTOs
{
    public class BookingDetailDTO
    {
        public int Id { get; set; }
        
        public int BookingId { get; set; }

        [MessageRequired]
        public int DishId { get; set; }

        [MessageRequired]
        public string? DishName { get; set; }

        public string? DishImage { get; set; }

        [MessageRequired]
        [NumberPositive]
        public int Quantity { get; set; }

        [MessageRequired]
        [NumberPositive]
        public double UnitPrice { get; set; }

        public BookingDetailStatusEnum Status { get; set; } = BookingDetailStatusEnum.Ordered;

        public double TotalPrice => UnitPrice * Quantity;
    }
}
