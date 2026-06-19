using System.Collections.Generic;

namespace SchoolApp.Service.Report
{
    public interface IReport<T> where T : class
    {
        void ExportReport(List<T> students, string courseName, string groupName);
    }
}
