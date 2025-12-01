using BusinessLogicLayer.Commons.Filters;

namespace BusinessLogicLayer.DTOs.FilterDTOs
{
    public class IngredientFilterDTO : FilterDTO
    {
        [FilterField(FilterOperationEnum.Contains)]
        public string? Name { get; set; }
    }
}
