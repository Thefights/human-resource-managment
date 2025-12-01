using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models.UserAttendances;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Data.Seeds
{
    public static class AttendanceSeed
    {
        public static DataBuilder GenerateAttendanceSeed(this EntityTypeBuilder entityBuilder)
        {
            var entities = new List<Attendance>()
            {
                new Attendance
                {
                    Id = 1,
                    LogType = AttendanceLogTypeEnum.CheckIn,
                    LogTime = new DateTime(2023, 01, 20, 8, 0, 0),
                    UserId = 1
                },
                new Attendance
                {
                    Id = 2,
                    LogType = AttendanceLogTypeEnum.CheckIn,
                    LogTime = new DateTime(2023, 01, 20, 8, 10, 0),
                    UserId = 2
                },
                new Attendance
                {
                    Id = 3,
                    LogType = AttendanceLogTypeEnum.CheckOut,
                    LogTime = new DateTime(2023, 01, 20, 8, 20, 0),
                    UserId = 3
                },
                new Attendance
                {
                    Id = 4,
                    LogType = AttendanceLogTypeEnum.CheckOut,
                    LogTime = new DateTime(2023, 01, 20, 8, 30, 0),
                    UserId = 4
                },
            };

            return entityBuilder.HasData(entities);
        }
    }
}
