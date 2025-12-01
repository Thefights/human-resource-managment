using BusinessLogicLayer.Implements.Base;
using BusinessLogicLayer.Interfaces.Services.DishIngredientServices;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models.Dishes;

namespace BusinessLogicLayer.Implements.Services.DishIngredientServices
{
    public class DishCategoryService(IUnitOfWork _unitOfWork) : CrudService<DishCategory>(_unitOfWork), IDishCategoryService;
}
