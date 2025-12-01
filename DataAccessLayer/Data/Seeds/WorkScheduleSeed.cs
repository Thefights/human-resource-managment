using DataAccessLayer.Models.UserAttendances;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Data.Seeds
{
    public static class WorkScheduleSeed
    {
        public static DataBuilder GenerateWorkScheduleSeed(this EntityTypeBuilder entityBuilder)
        {
            var entities = new List<WorkSchedule>
            {
                new WorkSchedule
                {
                    Id = 1,
                    WorkDate = new DateOnly(2023, 06, 01),
                    CreatedAt = new DateTime(2023, 05, 25),
                    UserId = 1,
                    ShiftId = 1  // Morning Shift
                },
                new WorkSchedule
                {
                    Id = 2,
                    WorkDate = new DateOnly(2023, 06, 01),
                    CreatedAt = new DateTime(2023, 05, 25),
                    UserId = 2,
                    ShiftId = 2  // Afternoon Shift
                },
                new WorkSchedule
                {
                    Id = 3,
                    WorkDate = new DateOnly(2023, 06, 01),
                    CreatedAt = new DateTime(2023, 05, 25),
                    UserId = 3,
                    ShiftId = 3  // Night Shift
                },
                new WorkSchedule
                {
                    Id = 4,
                    WorkDate = new DateOnly(2023, 06, 02),
                    CreatedAt = new DateTime(2023, 05, 26),
                    UserId = 4,
                    ShiftId = 1  // Morning Shift
                }
            };

            return entityBuilder.HasData(entities);
        }
    }
}