using DataAccessLayer.Models.Bookings;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Data.Seeds
{
    public static class TableSeed
    {
        public static DataBuilder GenerateTableSeed(this EntityTypeBuilder entityBuilder)
        {
            var entities = new List<Table>();

            for (int i = 1; i <= 20; i++)
            {
                entities.Add(new Table
                {
                    Id = i,
                    Number = i,
                    CreationDate = new DateTime(2023, 06, 25)
                });
            }

            return entityBuilder.HasData(entities);
        }
    }
}
