using SchoolApp.DTO;
using System;
using System.Collections.Generic;
using Xceed.Document.NET;
using Xceed.Words.NET;

namespace SchoolApp.Service.Report.MSWord
{
    public class ReportMSWord
    {
        private string _pathFile;

        public ReportMSWord(string pathFile)
        {
            if (pathFile is null)
            {
                throw new ArgumentNullException(nameof(pathFile));
            }

            _pathFile = pathFile;
        }

        public void Report(List<StudentDTO> students, string courseName, string groupName)
        {
            using (DocX document = DocX.Create(_pathFile))
            {
                AddHeaderReport(document, courseName, groupName);
                AddListStudents(document, students);

                document.Save();
            }
        }

        private void AddHeaderReport(DocX doc, string courseName, string groupName)
        {
            Paragraph p = doc.InsertParagraph();

            p.Append("Students list")
                .UnderlineStyle(UnderlineStyle.singleLine)
                .Bold(true)
                .FontSize(20)
                .Alignment = Alignment.center;

            doc.InsertParagraph();

            p = doc.InsertParagraph();
            p.Append($"Course: {courseName}")
                .FontSize(14);
            p.IndentationBefore = 250;

            p = doc.InsertParagraph();
            p.Append($"Group: {groupName}")
                .FontSize(14);
            p.IndentationBefore = 250;

            doc.InsertParagraph();
        }

        private void AddListStudents(DocX doc, List<StudentDTO> students)
        {
            List listStudents = doc.AddList(listType: ListItemType.Numbered, startNumber: 1);
            for (int i = 0; i < students.Count; i++)
            {
                doc.AddListItem(listStudents, $"{students[i].FirstName} {students[i].LastName}");
            }

            doc.InsertList(listStudents);
        }
    }
}
