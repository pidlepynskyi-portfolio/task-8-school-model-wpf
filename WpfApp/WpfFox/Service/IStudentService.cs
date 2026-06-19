using SchoolApp.DTO;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp.Service
{
    public interface IStudentService
    {
        Task<List<StudentDTO>> GetStudentsOfGroupAsync(int? groupId);
        Task CreateStudentAsync(StudentDTO studentDTO);
        Task UpdateStudentAsync(StudentDTO studentDTO);
        Task DeleteStudentAsync(int? id);
        Task DeleteAllStudentsOfGroupAsync(int? groupId);
        StringBuilder GetLinesTextStudents(IEnumerable<StudentDTO> students);
        Task InsertListStudentsFromCSVText(int? groupId, string[] textData);
        Task AddBatchStudentsAsync(List<StudentDTO> studentsDTO);
    }
}
