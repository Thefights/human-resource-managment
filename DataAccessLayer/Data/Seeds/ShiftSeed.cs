using DataAccessLayer.Models.UserAttendances;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Data.Seeds
{
    public static class ShiftSeed
    {
        public static DataBuilder GenerateShiftSeed(this EntityTypeBuilder entityBuilder)
        {
            var entities = new List<Shift>
            {
                new Shift
                {
                    Id = 1,
                    Name = "Morning Shift",
                    Description = "Standard morning working hours",
                    StartTime = new TimeOnly(6, 0),
                    EndTime = new TimeOnly(14, 0)
                },
                new Shift
                {
                    Id = 2,
                    Name = "Afternoon Shift",
                    Description = "Standard afternoon working hours",
                    StartTime = new TimeOnly(14, 0),
                    EndTime = new TimeOnly(22, 0)
                },
                new Shift
                {
                    Id = 3,
                    Name = "Night Shift",
                    Description = "Late night working hours",
                    StartTime = new TimeOnly(22, 0),
                    EndTime = new TimeOnly(6, 0)
                },
                new Shift
                {
                    Id = 4,
                    Name = "Full Day",
                    Description = "Extended working hours for special events",
                    StartTime = new TimeOnly(8, 0),
                    EndTime = new TimeOnly(20, 0)
                }
            };

            return entityBuilder.HasData(entities);
        }
    }
}