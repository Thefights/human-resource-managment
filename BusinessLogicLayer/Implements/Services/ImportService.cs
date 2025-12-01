using BusinessLogicLayer.Commons.Exceptions;
using BusinessLogicLayer.Implements.Base;
using BusinessLogicLayer.Interfaces.Services.ImportServices;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models.Ingredients;

namespace BusinessLogicLayer.Implements.Services
{
    public class ImportService(IUnitOfWork _unitOfWork)
        : CrudService<Import>(_unitOfWork, ["ImportDetails", "ImportDetails.Ingredient", "User"]), IImportService
    {
        public override async Task UpdateAsync(Import updatedEntity)
        {
            var importRepo = _unitOfWork.Repository<Import>();
            var detailRepo = _unitOfWork.Repository<ImportDetail>();

            var existingImport = await importRepo.GetByIdAsync(updatedEntity.Id, ["ImportDetails"]);
            if (existingImport == null)
            {
                throw new DataNotFoundException(typeof(Import), updatedEntity.Id);
            }

            existingImport.Note = updatedEntity.Note;
            existingImport.SupplierName = updatedEntity.SupplierName;
            existingImport.UserId = updatedEntity.UserId;

            foreach (var oldDetail in existingImport.ImportDetails.ToList())
            {
                if (!updatedEntity.ImportDetails.Any(d => d.IngredientId == oldDetail.IngredientId))
                {
                    detailRepo.Remove(oldDetail);
                }
            }

            foreach (var newDetail in updatedEntity.ImportDetails)
            {
                var matched = existingImport.ImportDetails.FirstOrDefault(d => d.IngredientId == newDetail.IngredientId);
                if (matched != null)
                {
                    matched.Quantity = newDetail.Quantity;
                    matched.UnitPrice = newDetail.UnitPrice;
                }
                else
                {
                    existingImport.ImportDetails.Add(new ImportDetail
                    {
                        IngredientId = newDetail.IngredientId,
                        Quantity = newDetail.Quantity,
                        UnitPrice = newDetail.UnitPrice,
                        ImportId = existingImport.Id
                    });
                }
            }
            importRepo.Update(existingImport);
            await _unitOfWork.SaveChangeAsync();
        }
    }
}

