using DataAccessLayer.Models.Ingredients;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Data.Seeds
{
    public static class ImportSeed
    {
        public static DataBuilder GenerateImportSeed(this EntityTypeBuilder entityBuilder)
        {
            var entities = new List<Import>
            {
                new Import
                {
                    Id = 1,
                    ImportDate = new DateTime(2024, 5, 1),
                    SupplierName = "FreshFarm Co.",
                    Note = "First batch of fresh produce.",
                    UserId = 1
                },
                new Import
                {
                    Id = 2,
                    ImportDate = new DateTime(2024, 5, 2),
                    SupplierName = "MeatMaster Ltd.",
                    Note = "Chicken and shrimp delivery.",
                    UserId = 2
                },
                new Import
                {
                    Id = 3,
                    ImportDate = new DateTime(2024, 5, 3),
                    SupplierName = "SpiceWorks",
                    Note = "Seasoning ingredients.",
                    UserId = 1
                }
            };

            return entityBuilder.HasData(entities);
        }
    }
}
