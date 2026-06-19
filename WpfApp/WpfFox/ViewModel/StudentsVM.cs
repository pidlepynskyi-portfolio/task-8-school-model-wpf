using SchoolApp.DTO;
using SchoolApp.Service;
using SchoolApp.Service.CRUDCommand;
using SchoolApp.Service.CSV;
using SchoolApp.Service.Report.MSWord;
using SchoolApp.Service.Report.PDF;
using SchoolApp.Utilites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WpfFox;

namespace SchoolApp.ViewModel
{
    public class StudentsVM : ViewModelBase
    {
        private IStudentService _studentService;
        private IGroupService _groupService;
        private CSVService _csvService;
        private IDialogService _dialogService;
        private ICRUDCommandService _CRUDCommandService;
        private int _groupId;

        private List<StudentDTO> _studentsDTO;
        public List<StudentDTO> StudentsDTO
        {
            get { return _studentsDTO; }
            set
            {
                _studentsDTO = value;
                OnPropertyChanged(nameof(StudentsDTO));
            }
        }

        private StudentDTO _selectedStudentDTO;
        public StudentDTO SelectedStudentDTO
        {
            get { return _selectedStudentDTO; }
            set
            {
                _selectedStudentDTO = value;
                OnPropertyChanged(nameof(SelectedStudentDTO));
            }
        }

        public ICommand AddItemCommand { get; set; }
        public ICommand EditItemCommand { get; set; }
        public ICommand DeleteItemCommand { get; set; }
        public ICommand ExportStudentsCommand { get; set; }
        public ICommand ImportStudentsCommand { get; set; }
        public ICommand ReportDocxCommand { get; set; }
        public ICommand ReportPDFCommand { get; set; }

        public StudentsVM(int groupId)
        {
            InitializeInstance(groupId);
        }

        private async void InitializeInstance(int groupId)
        {
            _groupId = groupId;

            AddItemCommand = new RelayCommand(AddItem);
            EditItemCommand = new RelayCommand(EditItem);
            DeleteItemCommand = new RelayCommand(DeleteItem);
            ExportStudentsCommand = new RelayCommand(ExportStudents);
            ImportStudentsCommand = new RelayCommand(ImportStudents);
            ReportDocxCommand = new RelayCommand(ReportDocx);
            ReportPDFCommand = new RelayCommand(ReportPDF);

            _studentService = new StudentService(App.EFUnitOfWork);
            _groupService = new GroupService(App.EFUnitOfWork);
            _CRUDCommandService = new StudentCRUDCommandService(_studentService, Utilites.Enums.ViewEnum.List);
            _csvService = new CSVService();
            _dialogService = new DefaultDialogService();

            StudentsDTO = await _studentService.GetStudentsOfGroupAsync(_groupId);
        }

        private async void AddItem(object obj)
        {
            try
            {
                await _CRUDCommandService.AddItemAsync(new StudentDTO() { GroupId = _groupId });
                await Reload(_groupId);
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage(ex.Message);
            }
        }

        private async void EditItem(object obj)
        {
            try
            {
                await _CRUDCommandService.EditItemAsync(_selectedStudentDTO);
                await Reload(_groupId);
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage(ex.Message);
            }
        }

        private async void DeleteItem(object obj)
        {
            try
            {
                await _CRUDCommandService.DeleteItemAsync(_selectedStudentDTO);
                await Reload(_groupId);
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage(ex.Message);
            }
        }

        private void ExportStudents(object obj)
        {
            try
            {
                string filter = "CSV|*.csv";
                if (_dialogService.SaveFileDialog(filter) == true)
                {
                    _csvService.Write(_dialogService.FilePath, StudentsDTO);
                    _dialogService.ShowMessage("Exported students!");
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage(ex.Message);
            }
        }

        private async void ImportStudents(object obj)
        {
            try
            {
                bool statusClearStudentsOfGroup = false;

                if (_studentsDTO.Count() > 0)
                {
                    var result = MessageBox.Show("This group not empty! Clear this group?", "WARNING", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                    if (result == MessageBoxResult.Cancel)
                    {
                        throw new Exception("Canceled impord data!");
                    }

                    statusClearStudentsOfGroup = true;
                }

                string filter = "CSV|*.csv";

                if (_dialogService.OpenFileDialog(filter) == true)
                {
                    List<StudentDTO> students = _csvService.Read(_dialogService.FilePath);

                    if (statusClearStudentsOfGroup)
                    {
                        await _studentService.DeleteAllStudentsOfGroupAsync(_groupId);
                    }

                    await _studentService.AddBatchStudentsAsync(students);
                    await Reload(_groupId);

                    _dialogService.ShowMessage("Imported students!");
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage(ex.Message);
            }
        }

        private async void ReportDocx(object obj)
        {
            try
            {
                string filter = "MSWord|*.docx";

                if (_dialogService.SaveFileDialog(filter) == false)
                {
                    return;
                }

                GroupDTO groupDTO = await _groupService.GetGroupWithMasterAsync(_groupId);

                ReportMSWord reportMSWord = new ReportMSWord(_dialogService.FilePath);
                reportMSWord.Report(_studentsDTO, groupDTO.Name, groupDTO.courseDTO.Name);
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage(ex.Message);
            }
        }

        private async void ReportPDF(object obj)
        {
            try
            {
                GroupDTO groupDTO = await _groupService.GetGroupWithMasterAsync(_groupId);

                ReportPDF reportPDF = new ReportPDF();
                reportPDF.ExportReport(_studentsDTO, groupDTO.Name, groupDTO.courseDTO.Name);
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage(ex.Message);
            }
        }

        private async Task Reload(int? groupId)
        {
            StudentsDTO = await _studentService.GetStudentsOfGroupAsync(groupId);
        }
    }
}
