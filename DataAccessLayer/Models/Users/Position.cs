using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models.Users
{
    [Index(nameof(Name), IsUnique = true)]
    public class Position : BaseEntity
    {
        [MessageRequired]
        [MessageMaxLength(255)]
        public string? Name { get; set; }

        [MessageRequired]
        [MessageMaxLength(1000)]
        public string? Description { get; set; }

        [NumberPositive]
        public double HourlyRate { get; set; }

        [MessageRequired]
        [MessageMaxLength(255)]
        public string? RollbackRoute { get; set; } = "/";

        public virtual ICollection<PositionPermission> PositionPermissions { get; set; } = [];
        public virtual ICollection<User> Users { get; set; } = [];

        public bool IsAllowRoute(string route)
        {
            if (string.IsNullOrEmpty(route))
                return false;

            if (route.Equals(RollbackRoute, StringComparison.OrdinalIgnoreCase))
                return true;

            string[] writeKeywords = ["Create", "Update", "Delete", "Edit"];

            foreach (var permission in PositionPermissions)
            {
                if (string.IsNullOrEmpty(permission.PermittedRoute))
                    continue;

                if (route.StartsWith(permission.PermittedRoute, StringComparison.OrdinalIgnoreCase))
                {
                    bool isWriteRoute = writeKeywords.Any(keyword =>
                        route.Contains(keyword, StringComparison.OrdinalIgnoreCase));

                    if (!isWriteRoute || permission.CanWrite)
                        return true;
                }
            }

            return false;
        }
    }
}