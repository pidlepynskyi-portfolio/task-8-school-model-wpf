using System.Linq.Expressions;

namespace SchoolModel.Repositories
{
    public interface IStudentRepository<T> : IRepository<T> where T : class
    {
        Task<List<U>> GetStudentsOfGroupWithProjectionAsync<U>(int? groupId, Expression<Func<T, U>> selector);
        Task DeleteAllStudentsOfGroupAsync(int? groupId);
    }
}
