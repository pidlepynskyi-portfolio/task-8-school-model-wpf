using System.Linq.Expressions;

namespace SchoolModel.Repositories
{
    public interface IGroupRepository<T> : IRepository<T> where T : class
    {
        Task<IEnumerable<U>> GetAllGroupsWithProjectionAsync<U>(Expression<Func<T, U>> selector);
        Task<IEnumerable<U>> GetGroupsOfCourseWithProjectionAsync<U>(int? courseId, Expression<Func<T, U>> selector);
        Task<T> GetWithDetailAsync(int? id);
        Task<U> GetWithMasterProjectionAsync<U>(int? groupId, Expression<Func<T, U>> selector);
    }
}
