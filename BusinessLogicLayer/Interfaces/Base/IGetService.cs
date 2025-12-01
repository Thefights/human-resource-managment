using BusinessLogicLayer.Commons.Filters;
using DataAccessLayer.Commons.EntityAbstractions;
using Gridify;

namespace BusinessLogicLayer.Interfaces.Base
{
    public interface IGetService<TModel>
        where TModel : Entity
    {
        Task<List<TModel>> GetAllAsync();
        Task<Paging<TModel>> GetAllPaginatedAsync(FilterDTO filterDTO);
        Task<TModel> GetByIdAsync(int id);
    }
}
