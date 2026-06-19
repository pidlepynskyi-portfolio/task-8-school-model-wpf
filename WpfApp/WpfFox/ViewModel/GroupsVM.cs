using SchoolApp.Utilites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using WpfFox;
using SchoolApp.DTO;
using SchoolApp.Service;
using SchoolApp.Service.CRUDCommand;
using SchoolApp.Service.Report.PDF;
using SchoolApp.Service.CSV;
using SchoolApp.Service.Report.MSWord;

namespace SchoolApp.ViewModel
{
    public class GroupsVM : ViewModelBase
    {
        private IGroupService _groupService;
        private IStudentService _studentService;
        private IDialogService _dialogService;
        private ICRUDCommandService _CRUDCommandService;
        private CSVService _csvService;
        private int _courseId;

        private IEnumerable<GroupDTO> _groupsDTO;
        public IEnumerable<GroupDTO> GroupsDTO
        {
            get { return _groupsDTO; }
            set
            {
                _groupsDTO = value;
                OnPropertyChanged(nameof(GroupsDTO));
            }
        }

        private GroupDTO _selectedGroupDTO;
        public GroupDTO SelectedGroupDTO
        {
            get { return _selectedGroupDTO; }
            set
            {
                _selectedGroupDTO = value;
                SchoolVM.SetValueIsEnabledItemMenuGroup(this);
                OnPropertyChanged(nameof(SelectedGroupDTO));
            }
        }

        public ICommand ShowStudentsCommand { get; set; }
        public ICommand ShowTutorsCommand { get; set; }
        public ICommand AddItemCommand { get; set; }
        public ICommand EditItemCommand { get; set; }
        public ICommand DeleteItemCommand { get; set; }
        public ICommand ExportStudentsCommand { get; set; }
        public ICommand ImportStudentsCommand { get; set; }
        public ICommand ReportDocxCommand { get; set; }
        public ICommand ReportPDFCommand { get; set; }


        public GroupsVM(int courseId)
        {
            InitializeInstance(courseId);
        }


        private async void InitializeInstance(int courseId)
        {
            _courseId = courseId;

            ShowStudentsCommand = new RelayCommand(ShowStudents);
            ShowTutorsCommand = new RelayCommand(ShowTutors);
            AddItemCommand = new RelayCommand(AddItem);
            EditItemCommand = new RelayCommand(EditItem);
            DeleteItemCommand = new RelayCommand(DeleteItem);
            ExportStudentsCommand = new RelayCommand(ExportStudents);
            ImportStudentsCommand = new RelayCommand(ImportStudents);
            ReportDocxCommand = new RelayCommand(ReportDocx);
            ReportPDFCommand = new RelayCommand(ReportPDF);

            _dialogService = new DefaultDialogService();
            _groupService = new GroupService(App.EFUnitOfWork);
            _studentService = new StudentService(App.EFUnitOfWork);
            _CRUDCommandService = new GroupCRUDCommandService(_groupService, Utilites.Enums.ViewEnum.List);
            _csvService = new CSVService();

            await LoadData(_courseId);
        }

        private void ShowStudents(object obj)
        {
            SchoolVM.SetCurrentViewModel(new StudentsVM(_selectedGroupDTO.GroupId));
        }

        private void ShowTutors(object obj)
        {
            SchoolVM.SetCurrentViewModel(new TutorsVM(_selectedGroupDTO.GroupId));
        }

        private async void AddItem(object obj)
        {
            try
            {
                await _CRUDCommandService.AddItemAsync(new GroupDTO() { CourseId = _courseId });
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage(ex.Message);
            }

            await Reload(_courseId);
        }

        private async void EditItem(object obj)
        {
            try
            {
                await _CRUDCommandService.EditItemAsync(_selectedGroupDTO);
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage(ex.Message);
            }

            await Reload(_courseId);
        }

        private async void DeleteItem(object obj)
        {
            try
            {
                await _CRUDCommandService.DeleteItemAsync(_selectedGroupDTO);
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage(ex.Message);
            }

            await Reload(_courseId);
        }

        private async Task LoadData(int? courseId)
        {
            try
            {
                GroupsDTO = await _groupService.GetGroupsOfCourseAsync(courseId);
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage(ex.Message);
            }
        }

        private async Task Reload(int? courseId)
        {
            await LoadData(courseId);
        }
        
        private async void ExportStudents(object obj)
        {
            try
            {
                string filter = "CSV|*.csv";
                if (_dialogService.SaveFileDialog(filter) == false)
                {
                    return;
                }

                var students = await _studentService.GetStudentsOfGroupAsync(_selectedGroupDTO.GroupId);

                _csvService.Write(_dialogService.FilePath, students);

                _dialogService.ShowMessage("Exported students!");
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
                var groupId = _selectedGroupDTO.GroupId;
                var students = await _studentService.GetStudentsOfGroupAsync(groupId);
                bool statusClearStudentsOfGroup = false;

                if (students.Count() > 0)
                {
                    var result = MessageBox.Show("This group not empty! Clear this group?", "WARNING", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                    if (result == MessageBoxResult.Cancel)
                    {
                        throw new Exception("Canceled impord data!");
                    }

                    statusClearStudentsOfGroup = true;
                }

                string filter = "CSV|*.csv";

                if (_dialogService.OpenFileDialog(filter) == false)
                {
                    return;
                }

                List<StudentDTO> studentsFromFile = _csvService.Read(_dialogService.FilePath);

                if (statusClearStudentsOfGroup)
                {
                    await _studentService.DeleteAllStudentsOfGroupAsync(groupId);
                }

                await _studentService.AddBatchStudentsAsync(studentsFromFile);
                await Reload(_courseId);

                _dialogService.ShowMessage("Imported students!");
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

                var groupId = _selectedGroupDTO.GroupId;
                var students = await _studentService.GetStudentsOfGroupAsync(groupId);
                GroupDTO groupDTO = await _groupService.GetGroupWithMasterAsync(groupId);

                ReportMSWord reportMSWord = new ReportMSWord(_dialogService.FilePath);
                reportMSWord.Report(students, groupDTO.Name, groupDTO.courseDTO.Name);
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
                var groupId = _selectedGroupDTO.GroupId;
                var students = await _studentService.GetStudentsOfGroupAsync(groupId);
                GroupDTO groupDTO = await _groupService.GetGroupWithMasterAsync(groupId);

                ReportPDF reportPDF = new ReportPDF();
                reportPDF.ExportReport(students, groupDTO.Name, groupDTO.courseDTO.Name);
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage(ex.Message);
            }
        }
    }
}
