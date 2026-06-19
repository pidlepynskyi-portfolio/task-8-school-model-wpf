using SchoolModel.DataSourse;
using SchoolModel.Entities;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace SchoolModel.Repositories
{
    public class CourseRepository : ICourseRepository<Course>
    {
        private readonly SchoolContext _dbContext;

        public CourseRepository(SchoolContext schoolContext)
        {
            if (schoolContext == null)
            {
                throw new ArgumentNullException(nameof(schoolContext));
            }

            _dbContext = schoolContext;
        }

        public async Task<IEnumerable<TResult>> GetAllWithProjectionAsync<TResult>(Expression<Func<Course, TResult>> selector)
        {
            if (selector is null)
            {
                throw new ArgumentNullException(nameof(selector));
            }

            var result = await _dbContext.Courses
                .Select(selector)
                .ToListAsync();

            return result;
        }

        public async Task<Course> GetAsync(int? courseId)
        {
            if (courseId == null)
            {
                throw new ArgumentNullException(nameof(courseId));
            }

            var course = await _dbContext.Courses
                .Where(c => c.Id == courseId)
                .SingleOrDefaultAsync();

            return course;
        }

        public async Task<Course> GetWithDetailAsync(int? courseId)
        {
            if (courseId == null)
            {
                throw new ArgumentNullException(nameof(courseId));
            }

            var course = await _dbContext.Courses
                .Include(p => p.Groups)
                .Where(c => c.Id == courseId)
                .SingleOrDefaultAsync();

            return course;
        }

        public async Task CreateAsync(Course course)
        {
            if (course is null)
            {
                throw new ArgumentNullException(nameof(course));
            }

            await _dbContext.Courses.AddAsync(course);
        }

        public void Update(Course course)
        {
            if (course is null)
            {
                throw new ArgumentNullException(nameof(course));
            }

            _dbContext.Courses.Update(course);
        }

        public void Delete(Course course)
        {
            if (course is null)
            {
                throw new ArgumentNullException(nameof(course));
            }

            if (course.Groups is null)
            {
                throw new NullReferenceException(nameof(course.Groups));
            }

            if (course.Groups.Count > 0)
            {
                throw new Exception("Deleting is not possible. \n\n" +
                    "Please clear the list of groups in this course!");
            }

            _dbContext.Courses.Remove(course);
        }
    }
}
