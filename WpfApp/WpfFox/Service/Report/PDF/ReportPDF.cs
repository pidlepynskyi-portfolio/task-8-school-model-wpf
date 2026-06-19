using Microsoft.Win32;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using SchoolApp.DTO;
using System;
using System.Collections.Generic;

namespace SchoolApp.Service.Report.PDF
{
    public class ReportPDF : IReport<StudentDTO>
    {
        PdfDocument _document;
        PdfPage _page;
        XGraphics _gfx;

        public ReportPDF()
        {
            _document = new PdfDocument();
            _page = _document.AddPage();
            _gfx = XGraphics.FromPdfPage(_page);
        }

        public void ExportReport(List<StudentDTO> students, string courseName, string groupName)
        {
            _document.Info.Title = "Students list";

            CreateHeader();
            CreateDesc(courseName, groupName);
            DrawStudentsList(students);
            SaveDocument();
        }

        private void SaveDocument()
        {
            string filename = "";

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PDF|*.pdf";
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            if (saveFileDialog.ShowDialog() == false) {
                throw new Exception("Canceled report!");
            }

            filename = saveFileDialog.FileName;
            _document.Save(filename);
        }

        private void CreateHeader()
        {
            XFont fontH1 = new XFont("Verdana", 35);
            XStringFormat stringFormatH1 = new XStringFormat();
            stringFormatH1.Alignment = XStringAlignment.Center;

            _gfx.DrawString("Students list", fontH1, XBrushes.Black,
                new XRect(0, 10, _page.Width, 35),
                stringFormatH1);

            _gfx.DrawLine(new XPen(XColor.FromArgb(50, 30, 200))
                , new XPoint(_page.Width * 0.2, 50)
                , new XPoint(_page.Width - (_page.Width * 0.2), 50));
        }

        private void CreateDesc(string courseName, string groupName)
        {
            XFont fontH2 = new XFont("Verdana", 14);

            _gfx.DrawString($"Course: {courseName}", fontH2, XBrushes.Black,
                new XPoint((_page.Width * 0.5) + 5, 80));
            _gfx.DrawString($"Group: {groupName}", fontH2, XBrushes.Black,
                new XPoint((_page.Width * 0.5) + 5, 100));

        }

        private void DrawListForMainPage(List<StudentDTO> students, PropertiesDrawingList propsDrawingList, int maxNumLine = 0)
        {
            if (maxNumLine == 0)
            {
                maxNumLine = students.Count;
            }

            for (; propsDrawingList.NumItem < maxNumLine; propsDrawingList.NumItem++)
            {
                DrawItemList(students[propsDrawingList.NumItem], propsDrawingList);
            }
        }

        private void DrawItemList(StudentDTO student, PropertiesDrawingList propsDrawingList)
        {
            _gfx.DrawString($"{propsDrawingList.NumItem + 1} {student.FirstName} {student.LastName}"
                    , new XFont("Verdana", propsDrawingList.SizeText)
                    , XBrushes.Black
                    , new XPoint(propsDrawingList.PaddingX, propsDrawingList.CurrentYposition_text));

            propsDrawingList.SetNextCurrentYPosition();
        }

        private void DrawListForPages(List<StudentDTO> students, PropertiesDrawingList propsDrawingList)
        {
            int maxLinesFirstPage = 35;
            int maxLinesOtherPage = 45;
            int itemForNewPage = maxLinesFirstPage + maxLinesOtherPage;

            DrawListForMainPage(students, propsDrawingList, maxLinesFirstPage);

            _page = _document.AddPage();
            _gfx = XGraphics.FromPdfPage(_page);
            propsDrawingList.CurrentYposition_text = 50;


            for (; propsDrawingList.NumItem < students.Count; propsDrawingList.NumItem++)
            {
                if (propsDrawingList.NumItem != 0 && propsDrawingList.NumItem % itemForNewPage == 0)
                {
                    itemForNewPage += maxLinesOtherPage;
                    _page = _document.AddPage();
                    _gfx = XGraphics.FromPdfPage(_page);
                    propsDrawingList.CurrentYposition_text = 50;
                }

                DrawItemList(students[propsDrawingList.NumItem], propsDrawingList);
            }
        }

        private void DrawStudentsList(List<StudentDTO> students)
        {
            if (students.Count <= 40)
            {
                DrawListForMainPage(students, new PropertiesDrawingList());
            }
            else
            {
                DrawListForPages(students, new PropertiesDrawingList());
            }
        }
    }
}
