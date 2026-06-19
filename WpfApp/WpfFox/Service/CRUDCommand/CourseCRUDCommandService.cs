using SchoolApp.DTO;
using System;
using System.Threading.Tasks;
using SchoolApp.View;
using SchoolApp.Utilites.Enums;

namespace SchoolApp.Service.CRUDCommand
{
    public class CourseCRUDCommandService : ICRUDCommandService
    {
        private ICourseService _courseService;

        public CourseCRUDCommandService(ICourseService courseService)
        {
            _courseService = courseService;
        }

        public async Task AddItemAsync(object courseDTO)
        {
            if (courseDTO == null)
            {
                throw new ArgumentNullException(nameof(courseDTO));
            }

            try
            {
                CourseItemDialog CourseItemDialog = new CourseItemDialog(courseDTO as CourseDTO, ItemDialogCRUDEnum.Add);

                if (CourseItemDialog.ShowDialog() == true)
                {
                    await _courseService.CreateCourseAsync(CourseItemDialog.Course);
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task EditItemAsync(object courseDTO)
        {
            if (courseDTO == null)
            {
                throw new ArgumentNullException(nameof(courseDTO));
            }

            try
            {
                CourseItemDialog editCourse = new CourseItemDialog(courseDTO as CourseDTO, ItemDialogCRUDEnum.Edit);
                
                if (editCourse.ShowDialog() == true)
                {
                    await _courseService.UpdateCourseAsync(editCourse.Course);
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task DeleteItemAsync(object courseDTO)
        {
            if (courseDTO == null)
            {
                throw new ArgumentNullException(nameof(courseDTO));
            }

            try
            {
                CourseItemDialog deleteCourse = new CourseItemDialog(courseDTO as CourseDTO, ItemDialogCRUDEnum.Delete);

                if (deleteCourse.ShowDialog() == true)
                {
                    await _courseService.DeleteCourseAsync(deleteCourse.Course.CourseId);
                }
            }
            catch 
            {
                throw;
            }
        }
    }
}
