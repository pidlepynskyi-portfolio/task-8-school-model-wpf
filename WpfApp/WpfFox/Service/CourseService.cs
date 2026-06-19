using SchoolApp.DTO;
using SchoolModel.Entities;
using SchoolModel.Repositories;
using SchoolModel.UnitOfWork;
using SchoolModel.ValueObjects;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SchoolApp.Service
{
    public class CourseService : ICourseService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICourseRepository<Course> _courseRepository;

        public CourseService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));

            _courseRepository = unitOfWork.Courses;
        }

        public async Task<IEnumerable<CourseDTO>> GetAllCoursesAsync()
        {
            var courses = await _courseRepository.GetAllWithProjectionAsync(CourseDTO.CourseSelector);

            return courses;
        }

        public async Task CreateCourseAsync(CourseDTO courseModel)
        {
            if (courseModel is null)
            {
                throw new ArgumentNullException(nameof(courseModel));
            }

            var course = new Course(new DataCourse(courseModel.Name, courseModel.Description));

            try
            {
                await _courseRepository.CreateAsync(course);
                await _unitOfWork.Save();
            }
            catch
            {
                _courseRepository.Delete(course);
                throw;
            }
        }

        public async Task UpdateCourseAsync(CourseDTO courseModel)
        {
            if (courseModel is null)
            {
                throw new ArgumentNullException(nameof(courseModel));
            }

            var course = await _courseRepository.GetAsync(courseModel.CourseId);
            course.Change(new DataCourse(courseModel.Name, courseModel.Description));

            _courseRepository.Update(course);
            await _unitOfWork.Save();
        }

        public async Task DeleteCourseAsync(int? courseId)
        {
            if (courseId is null)
            {
                throw new ArgumentNullException(nameof(courseId));
            }
            
            var course = await _courseRepository.GetWithDetailAsync(courseId);

            _courseRepository.Delete(course);
            await _unitOfWork.Save();
        }
    }
}
