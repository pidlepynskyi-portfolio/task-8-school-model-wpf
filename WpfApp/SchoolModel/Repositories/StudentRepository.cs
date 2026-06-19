using SchoolModel.DataSourse;
using SchoolModel.Entities;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace SchoolModel.Repositories
{
    public class StudentRepository : IStudentRepository<Student>
    {
        private readonly SchoolContext _dbContext;

        public StudentRepository(SchoolContext schoolContext)
        {
            _dbContext = schoolContext;
        }

        public async Task<List<TResult>> GetStudentsOfGroupWithProjectionAsync<TResult>(int? groupId, Expression<Func<Student, TResult>> selector)
        {
            if (groupId is null)
            {
                throw new ArgumentNullException(nameof(groupId));
            }

            if (selector is null)
            {
                throw new ArgumentNullException(nameof(selector));
            }

            var result = await _dbContext.Students
                .Where(s => s.GroupId == groupId)
                .Select(selector)
                .ToListAsync();

            return result;
        }

        public async Task<Student> GetAsync(int? studentId)
        {
            if (studentId == null)
            {
                throw new ArgumentNullException(nameof(studentId));
            }

            var student = await _dbContext.Students
                .Where(g => g.Id == studentId)
                .SingleOrDefaultAsync();

            return student;
        }

        public async Task CreateAsync(Student student)
        {
            if (student is null)
            {
                throw new ArgumentNullException(nameof(student));
            }

            await _dbContext.Students.AddAsync(student);
        }

        public void Update(Student student)
        {
            if (student is null)
            {
                throw new ArgumentNullException(nameof(student));
            }

            _dbContext.Students.Update(student);
        }

        public void Delete(Student student)
        {
            if (student is null)
            {
                throw new ArgumentNullException(nameof(student));
            }

            _dbContext.Students.Remove(student);
        }

        public async Task DeleteAllStudentsOfGroupAsync(int? groupId)
        {
            if (groupId is null)
            {
                throw new ArgumentNullException(nameof(groupId));
            }

            await _dbContext.Students
                .Where(s => s.GroupId == groupId)
                .ExecuteDeleteAsync();
        }
    }
}
