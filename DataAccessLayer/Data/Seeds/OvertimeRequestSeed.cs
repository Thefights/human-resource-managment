using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models.UserAttendances;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Data.Seeds
{
    public static class OvertimeRequestSeed
    {
        public static DataBuilder GenerateOvertimeRequestSeed(this EntityTypeBuilder entityBuilder)
        {
            var entities = new List<OvertimeRequest>
            {
                new OvertimeRequest
                {
                    Id = 1,
                    OverTimeDate = new DateOnly(2024, 6, 15),
                    StartTime = new TimeOnly(18, 0),
                    EndTime = new TimeOnly(22, 0),
                    Reason = "Complete urgent project deadline",
                    UserId = 1,
                    OvertimeStatus = OvertimeRequestStatusEnum.Approved
                },
                new OvertimeRequest
                {
                    Id = 2,
                    OverTimeDate = new DateOnly(2024, 6, 15),
                    StartTime = new TimeOnly(19, 0),
                    EndTime = new TimeOnly(21, 0),
                    Reason = "Handle customer service emergency",
                    UserId = 2,
                    OvertimeStatus = OvertimeRequestStatusEnum.Pending
                },
                new OvertimeRequest
                {
                    Id = 3,
                    OverTimeDate = new DateOnly(2024, 6, 15),
                    StartTime = new TimeOnly(17, 30),
                    EndTime = new TimeOnly(20, 30),
                    Reason = "Marketing campaign preparation",
                    UserId = 3,
                    OvertimeStatus = OvertimeRequestStatusEnum.Rejected
                },
                new OvertimeRequest
                {
                    Id = 4,
                    OverTimeDate = new DateOnly(2024, 6, 15),
                    StartTime = new TimeOnly(20, 0),
                    EndTime = new TimeOnly(23, 0),
                    Reason = "Special event catering preparation",
                    UserId = 4,
                    OvertimeStatus = OvertimeRequestStatusEnum.Approved
                }
            };

            return entityBuilder.HasData(entities);
        }
    }
}