using CsvHelper.Configuration;
using SchoolApp.DTO;

namespace SchoolApp.Service.CSV
{
    public sealed class CSVStudentsDTOMap : ClassMap<StudentDTO>
    {
        public CSVStudentsDTOMap()
        {
            Map(s => s.StudentId).Name("STUDENT_ID");
            Map(s => s.GroupId).Name("GROUP_ID");
            Map(s => s.FirstName).Name("FIRST_NAME");
            Map(s => s.LastName).Name("LAST_NAME");
        }
    }
}
