using DataAccessLayer.Models.UserAttendances;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Data.Seeds
{
    public static class ShiftAssignmentSeed
    {
        public static DataBuilder GenerateWorkScheduleAssignmentSeed(this EntityTypeBuilder entityBuilder)
        {
            var entities = new List<WorkScheduleAssignment>
            {
                new WorkScheduleAssignment
                {
                    Id = 1,
                    CreatedAt = new DateTime(2024, 6, 15),
                    AssignById = 1,
                },
                new WorkScheduleAssignment
                {
                    Id = 2,
                    CreatedAt = new DateTime(2024, 6, 15),
                    AssignById = 2,
                },
                new WorkScheduleAssignment
                {
                    Id = 3,
                    CreatedAt = new DateTime(2024, 6, 16),
                    AssignById = 3,
                },
                new WorkScheduleAssignment
                {
                    Id = 4,
                    CreatedAt = new DateTime(2024, 6, 16),
                    AssignById = 4,
                }
            };

            return entityBuilder.HasData(entities);
        }
    }
}