using BusinessLogicLayer.Commons.Filters;

namespace BusinessLogicLayer.DTOs.FilterDTOs
{
    public class BlogFilterDTO : FilterDTO
    {
        [FilterField(FilterOperationEnum.Contains, TargetField: "Title")]
        public string? BlogTitle { get; set; }

        public override int PageSize { get; set; } = 8;
    }
}
