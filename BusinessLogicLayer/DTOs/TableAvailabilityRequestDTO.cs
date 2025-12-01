namespace BusinessLogicLayer.DTOs
{
    public class TableAvailabilityRequestDTO
    {
        public int TableId { get; set; }
        public DateOnly OrderDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
    }
}
