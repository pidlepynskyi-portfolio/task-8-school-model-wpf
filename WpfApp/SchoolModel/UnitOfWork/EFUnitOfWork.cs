using SchoolModel.DataSourse;
using SchoolModel.Entities;
using SchoolModel.Repositories;

namespace SchoolModel.UnitOfWork
{
    public class EFUnitOfWork : IUnitOfWork
    {
        private SchoolContext _dbContext;
        private CourseRepository _courseRepository;
        private GroupRepository _groupRepository;
        private StudentRepository _studentRepository;
        private TutorRepository _tourRepository;
        private bool _disposed = false;

        public EFUnitOfWork(SchoolContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));

            _courseRepository = new CourseRepository(dbContext);
            _groupRepository = new GroupRepository(dbContext);
            _studentRepository = new StudentRepository(dbContext);
            _tourRepository = new TutorRepository(dbContext);
        }

        public ICourseRepository<Course> Courses => _courseRepository;

        public IGroupRepository<Group> Groups => _groupRepository;

        public IStudentRepository<Student> Students => _studentRepository;

        public ITutorRepository<Tutor> Tutors => _tourRepository;


        public async Task Save()
        {
            await _dbContext.SaveChangesAsync();
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _dbContext.Dispose();
                }

                _disposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
