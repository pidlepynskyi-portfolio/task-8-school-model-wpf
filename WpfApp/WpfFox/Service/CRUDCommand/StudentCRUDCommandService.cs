using SchoolApp.DTO;
using SchoolApp.Utilites.Enums;
using SchoolApp.View;
using System;
using System.Threading.Tasks;

namespace SchoolApp.Service.CRUDCommand
{
    public class StudentCRUDCommandService : ICRUDCommandService
    {
        private IStudentService _studentService;
        private ViewEnum _viewEnum;

        public StudentCRUDCommandService(IStudentService studentService, ViewEnum viewEnum)
        {
            _studentService = studentService;
            _viewEnum = viewEnum;
        }

        public async Task AddItemAsync(object studentDTO)
        {
            if (studentDTO == null)
            {
                throw new ArgumentNullException(nameof(studentDTO));
            }

            try
            {
                StudentItemDialog StudentItemDialog = new StudentItemDialog(studentDTO as StudentDTO, ItemDialogCRUDEnum.Add, _viewEnum);

                if (StudentItemDialog.ShowDialog() == true)
                {
                    await _studentService.CreateStudentAsync(StudentItemDialog.Student);
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task EditItemAsync(object studentDTO)
        {
            if (studentDTO == null)
            {
                throw new ArgumentNullException(nameof(studentDTO));
            }

            try
            {
                StudentItemDialog editStudent = new StudentItemDialog(studentDTO as StudentDTO, ItemDialogCRUDEnum.Edit, _viewEnum);

                if (editStudent.ShowDialog() == true)
                {
                    await _studentService.UpdateStudentAsync(editStudent.Student);
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task DeleteItemAsync(object studentDTO)
        {
            if (studentDTO == null)
            {
                throw new ArgumentNullException(nameof(studentDTO));
            }

            try
            {
                StudentItemDialog deleteStudent = new StudentItemDialog(studentDTO as StudentDTO, ItemDialogCRUDEnum.Delete, _viewEnum);

                if (deleteStudent.ShowDialog() == true)
                {
                    await _studentService.DeleteStudentAsync(deleteStudent.Student.StudentId);
                }
            }
            catch
            {
                throw;
            }
        }
    }
}
