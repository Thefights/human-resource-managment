using DataAccessLayer.Models.Users;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Data.Seeds
{
    public static class PositionSeed
    {
        public static DataBuilder GeneratePositionSeed(this EntityTypeBuilder entityBuilder)
        {
            var entities = new List<Position>
            {
                new Position
                {
                    Id = 1,
                    Name = "Manager",
                    Description = "All permission",
                    HourlyRate = 5.5,
                    RollbackRoute = "/EmployeeManagement",
                },
                new Position
                {
                    Id = 2,
                    Name = "Waiter",
                    Description = "Waiter permission",
                    HourlyRate = 3.5,
                    RollbackRoute = "/BookingManagement"
                },
                new Position
                {
                    Id = 3,
                    Name = "Marketing",
                    Description = "Marketing permission",
                    HourlyRate = 4.5,
                    RollbackRoute = "/BlogManagement"
                },
                new Position
                {
                    Id = 4,
                    Name = "Chef",
                    Description = "Chef permission",
                    HourlyRate = 4.5,
                    RollbackRoute = "/BookingManagement"
                },
            };

            return entityBuilder.HasData(entities);
        }

        public static DataBuilder GeneratePositionPermissionSeed(this EntityTypeBuilder entityBuilder)
        {
            List<PositionPermission> entities =
            [
                // Manager Permission
                new() { Id = 1, PermittedRoute = "/EmployeeManagement", CanWrite = true, PositionId = 1},
                new() { Id = 2, PermittedRoute = "/EmployeeAttendanceManagement", CanWrite = true, PositionId = 1},
                new() { Id = 3, PermittedRoute = "/EmployeeSalaryManagement", CanWrite = true, PositionId = 1},
                new() { Id = 4, PermittedRoute = "/PositionManagement", CanWrite = true, PositionId = 1},
                new() { Id = 5, PermittedRoute = "/WorkScheduleManagement", CanWrite = true, PositionId = 1},
                new() { Id = 6, PermittedRoute = "/IngredientManagement", CanWrite = true, PositionId = 1},
                new() { Id = 7, PermittedRoute = "/IngredientCategoryManagement", CanWrite = true, PositionId = 1},
                new() { Id = 8, PermittedRoute = "/ImportManagement", CanWrite = true, PositionId = 1},
                new() { Id = 9, PermittedRoute = "/DishManagement", CanWrite = true, PositionId = 1},
                new() { Id = 10, PermittedRoute = "/DishCategoryManagement", CanWrite = true, PositionId = 1}

                // Waiter Permission (Later update)

                // Marketing Permission (Later update)

                // Chef Permission (Later update)
            ];

            return entityBuilder.HasData(entities);
        }
    }
}
