using SchoolModel.Entities;
using SchoolModel.Repositories;

namespace SchoolModel.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        ICourseRepository<Course> Courses { get; }
        IGroupRepository<Group> Groups { get; }
        IStudentRepository<Student> Students { get; }
        ITutorRepository<Tutor> Tutors { get; }

        Task Save();
    }
}
