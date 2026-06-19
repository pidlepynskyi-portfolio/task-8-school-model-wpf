using System.Linq.Expressions;

namespace SchoolModel.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<T> GetAsync(int? id);
        Task CreateAsync(T entity);
        
        void Update(T entity);
        void Delete(T entity);
    }
}
