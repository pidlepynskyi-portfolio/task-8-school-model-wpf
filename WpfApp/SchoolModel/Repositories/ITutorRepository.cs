using System.Linq.Expressions;

namespace SchoolModel.Repositories
{
    public interface ITutorRepository<T> : IRepository<T> where T : class
    {
        Task<List<U>> GetTutorsOfGroupWithProjectionAsync<U>(int? groupId, Expression<Func<T, U>> selector);
        Task DeleteAllTutorsOfGroupAsync(int? groupId);
    }
}
