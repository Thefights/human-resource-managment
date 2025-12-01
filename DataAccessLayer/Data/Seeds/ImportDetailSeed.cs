using DataAccessLayer.Models.Ingredients;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Data.Seeds
{
    public static class ImportDetailSeed
    {
        public static DataBuilder GenerateImportDetailSeed(this EntityTypeBuilder entityBuilder)
        {
            var entities = new List<ImportDetail>
            {
                new ImportDetail
                {
                    ImportId = 1,
                    IngredientId = 1,
                    Quantity = 10,
                    UnitPrice = 1.50
                },
                new ImportDetail
                {
                    ImportId = 1,
                    IngredientId = 5,
                    Quantity = 5,
                    UnitPrice = 2.00
                },
                new ImportDetail
                {
                    ImportId = 2,
                    IngredientId = 2,
                    Quantity = 8,
                    UnitPrice = 4.50
                },
                new ImportDetail
                {
                    ImportId = 2,
                    IngredientId = 4,
                    Quantity = 6,
                    UnitPrice = 6.00
                },
                new ImportDetail
                {
                    ImportId = 3,
                    IngredientId = 3,
                    Quantity = 2,
                    UnitPrice = 3.75
                }
            };

            return entityBuilder.HasData(entities);
        }
    }
}
