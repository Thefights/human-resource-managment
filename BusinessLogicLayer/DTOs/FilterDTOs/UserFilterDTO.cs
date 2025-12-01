using BusinessLogicLayer.Commons.Filters;

namespace BusinessLogicLayer.DTOs.FilterDTOs
{
    public class UserFilterDTO : FilterDTO
    {
        [FilterField(FilterOperationEnum.Contains)]
        public string? Name { get; set; } = string.Empty;
    }
}
