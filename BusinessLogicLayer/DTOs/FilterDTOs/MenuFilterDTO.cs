using BusinessLogicLayer.Commons.Filters;

namespace BusinessLogicLayer.DTOs.FilterDTOs
{
    public class MenuFilterDTO : FilterDTO
    {
        [FilterField(FilterOperationEnum.Contains)]
        public string Name { get; set; } = string.Empty;

        [FilterField(TargetField: "DishCategory.Name")]
        public string Category { get; set; } = string.Empty;

        public override int PageSize { get; set; } = 9;
    }
}
