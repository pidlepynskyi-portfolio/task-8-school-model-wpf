using SchoolApp.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SchoolApp.Service
{
    public interface ICourseService
    {
        Task<IEnumerable<CourseDTO>> GetAllCoursesAsync();
        Task CreateCourseAsync(CourseDTO course);
        Task UpdateCourseAsync(CourseDTO course);
        Task DeleteCourseAsync(int? courseId);
    }
}
