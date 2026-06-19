using SchoolApp.DTO;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using CsvHelper;

namespace SchoolApp.Service.CSV
{
    public class CSVService
    {
        public void Write(string pathFile, List<StudentDTO> listStudents)
        {
            using (var writer = new StreamWriter(pathFile))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csv.Context.RegisterClassMap<CSVStudentsDTOMap>();
                csv.WriteRecords(listStudents);
            }
        }

        public List<StudentDTO> Read(string pathFile)
        {
            List<StudentDTO> listStudents = null;

            using (var reader = new StreamReader(pathFile))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                csv.Context.RegisterClassMap<CSVStudentsDTOMap>();
                listStudents = csv.GetRecords<StudentDTO>().ToList();
            }

            return listStudents;
        }
    }
}
