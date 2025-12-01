using DataAccessLayer.Commons.EntityAnnotations;
using DataAccessLayer.Models.Users;

namespace BusinessLogicLayer.DTOs
{
    public class UpsertPositionDTO : Position
    {
        public List<PermissionInput> PermissionInputs { get; set; } = [];

        [MessageRequired]
        public string? DefaultPermission { get; set; }
    }

    public class PermissionInput
    {
        public string Route { get; set; } = string.Empty;
        public string Selected { get; set; } = string.Empty;
        public string CanWrite { get; set; } = string.Empty;
    }
}
