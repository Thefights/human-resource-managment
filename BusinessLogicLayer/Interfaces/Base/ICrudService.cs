using DataAccessLayer.Commons.EntityAbstractions;

namespace BusinessLogicLayer.Interfaces.Base
{
    public interface ICrudService<TModel> : IGetService<TModel>
        where TModel : Entity
    {
        Task CreateAsync(TModel entity);
        Task UpdateAsync(TModel updatedEntity);
        Task DeleteAsync(int id);
    }
}