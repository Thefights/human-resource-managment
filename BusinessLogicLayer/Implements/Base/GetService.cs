using BusinessLogicLayer.Commons.Exceptions;
using BusinessLogicLayer.Commons.Filters;
using BusinessLogicLayer.Interfaces.Base;
using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Interfaces.Base;
using Gridify;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogicLayer.Implements.Base
{
    public class GetService<TModel>(
        IUnitOfWork unitOfWork,
        string[]? includes = null)
            : IGetService<TModel>
                where TModel : BaseEntity
    {
        protected readonly IUnitOfWork _unitOfWork = unitOfWork;
        protected readonly string[]? _includes = includes;

        public virtual async Task<List<TModel>> GetAllAsync()
        {
            return await _unitOfWork.Repository<TModel>().GetAllAsync(includes: _includes);
        }

        public virtual async Task<Paging<TModel>> GetAllPaginatedAsync(FilterDTO filterDTO)
        {
            var query = _unitOfWork.Repository<TModel>().GetAllQueryable(includes: _includes);
            var count = query.Count();
            try
            {
                query = query.ApplyFiltering(filterDTO.Filter).ApplyOrdering(filterDTO.Sort);
                count = query.Count();
            }
            catch { }

            query = query.ApplyPaging(filterDTO.Page, filterDTO.PageSize);
            var entites = await query.ToListAsync();
            return new Paging<TModel>(count, entites);
        }

        public virtual async Task<TModel> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.Repository<TModel>().GetByIdAsync(id, _includes);
            if (entity == null)
            {
                throw new DataNotFoundException(typeof(TModel), id);
            }

            return entity;
        }
    }
}