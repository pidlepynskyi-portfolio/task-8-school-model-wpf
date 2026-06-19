using System.Linq.Expressions;

namespace SchoolModel.Repositories
{
    public interface ICourseRepository<T> : IRepository<T> where T : class
    {
        Task<IEnumerable<U>> GetAllWithProjectionAsync<U>(Expression<Func<T, U>> selector);
        Task<T> GetWithDetailAsync(int? courseId);
    }
}
