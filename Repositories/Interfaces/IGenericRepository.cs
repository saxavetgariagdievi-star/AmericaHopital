using MedicalServicePlatform.Modules.Base;

namespace MedicalServicePlatform.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<List<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        void Update(T entity);
        Task AddAsync(T entity);
        void Delete(T entity);
        IQueryable<T> Query();
        Task AddRangeAsync(List<T> entities);
        Task RemoveRangeAsync(List<T> entities);
    }
}