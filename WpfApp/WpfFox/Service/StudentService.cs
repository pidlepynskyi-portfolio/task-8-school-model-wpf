using SchoolApp.DTO;
using SchoolModel.Entities;
using SchoolModel.Repositories;
using SchoolModel.UnitOfWork;
using SchoolModel.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp.Service
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStudentRepository<Student> _studentRepository;
        //private readonly IGroupRepository<Group> _groupRepository;

        public StudentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));

            _studentRepository = unitOfWork.Students;
            //_groupRepository = unitOfWork.Groups;
        }

        public async Task<List<StudentDTO>> GetStudentsOfGroupAsync(int? groupId)
        {
            if (groupId is null)
            {
                throw new ArgumentNullException(nameof(groupId));
            }

            var students = await _studentRepository.GetStudentsOfGroupWithProjectionAsync(groupId, StudentDTO.StudentSelector);

            return students;
        }

        public async Task CreateStudentAsync(StudentDTO studentDTO)
        {
            if (studentDTO is null)
            {
                throw new ArgumentNullException(nameof(studentDTO));
            }

            var student = new Student(studentDTO.GroupId, new PersonName(new Name(studentDTO.FirstName), new Name(studentDTO.LastName)));

            await _studentRepository.CreateAsync(student);
            await _unitOfWork.Save();
        }

        public async Task AddBatchStudentsAsync(List<StudentDTO> studentsDTO)
        {
            if (studentsDTO is null)
            {
                throw new ArgumentNullException(nameof(studentsDTO));
            }

            foreach (StudentDTO studentDTO in studentsDTO)
            {
                var student = new Student(studentDTO.GroupId, new PersonName(new Name(studentDTO.FirstName), new Name(studentDTO.LastName)));
                await _studentRepository.CreateAsync(student);
            }

            await _unitOfWork.Save();
        }

        public async Task UpdateStudentAsync(StudentDTO studentDTO)
        {
            if (studentDTO is null)
            {
                throw new ArgumentNullException(nameof(studentDTO));
            }

            var student = await _studentRepository.GetAsync(studentDTO.StudentId);
            student.Change(studentDTO.GroupId, new PersonName(new Name(studentDTO.FirstName), new Name(studentDTO.LastName)));

            _studentRepository.Update(student);
            await _unitOfWork.Save();
        }

        public async Task DeleteStudentAsync(int? studentId)
        {
            if (studentId is null)
            {
                throw new ArgumentNullException(nameof(studentId));
            }

            var student = await _studentRepository.GetAsync(studentId);

            _studentRepository.Delete(student);
            await _unitOfWork.Save();
        }

        public async Task DeleteAllStudentsOfGroupAsync(int? groupId)
        {
            if (groupId is null)
            {
                throw new ArgumentNullException(nameof(groupId));
            }

            await _studentRepository.DeleteAllStudentsOfGroupAsync(groupId);
        }

        public StringBuilder GetLinesTextStudents(IEnumerable<StudentDTO> students)
        {
            StringBuilder exportString = new StringBuilder();
            string separator = ",";

            String[] headersFileds = { "StudentId", "FirstName", "LastName", "GroupId" };
            exportString.AppendLine(String.Join(separator, headersFileds));

            foreach (StudentDTO student in students)
            {
                String[] newLine = { student.StudentId.ToString(), student.FirstName, student.LastName, student.GroupId.ToString() };
                exportString.AppendLine(String.Join(separator, newLine));
            }

            return exportString;
        }

        public async Task InsertListStudentsFromCSVText(int? groupId, string[] textData)
        {
            string separator = ",";
            Dictionary<string, int> headers = GetNameFields(textData, separator);
            List<string[]> strings = GetListValueStringsOfStudent(textData, separator);
            List<StudentDTO> students = SetListStudentsDTO(groupId, strings, headers);

            foreach (var student in students)
            {
                await CreateStudentAsync(student);
            }
        }

        private Dictionary<string, int> GetNameFields(string[] textData, string separator)
        {
            string headerLine = textData[0].ToString();

            String[] headersFields = headerLine.Split(separator);
            var headers = new Dictionary<string, int>();

            for (int i = 0; i < headersFields.Length; i++)
            {
                headers.Add(headersFields[i], i);
            }

            return headers;
        }

        private List<string[]> GetListValueStringsOfStudent(string[] textData, string separator)
        {
            List<string[]> strings = new List<string[]>();

            for (int i = 1; i < textData.Length; i++)
            {
                strings.Add(textData[i].ToString().Split(separator));
            }

            return strings;
        }

        private List<StudentDTO> SetListStudentsDTO(int? groupId, List<string[]> strings, Dictionary<string, int> headers)
        {
            List<StudentDTO> students = new List<StudentDTO>();
            foreach (var items in strings)
            {
                StudentDTO student = new StudentDTO()
                {
                    FirstName = items[headers["FirstName"]],
                    LastName = items[headers["LastName"]],
                    GroupId = groupId
                };

                students.Add(student);
            }

            return students;
        }
    }
}
