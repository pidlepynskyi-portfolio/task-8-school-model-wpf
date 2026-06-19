using SchoolApp.DTO;
using SchoolApp.Service;
using SchoolApp.Service.CRUDCommand;
using SchoolApp.Service.CSV;
using SchoolApp.Service.Report.MSWord;
using SchoolApp.Service.Report.PDF;
using SchoolApp.Utilites;
using SchoolApp.Utilites.Enums;
using SchoolApp.View.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WpfFox;

namespace SchoolApp.ViewModel
{
    public class TreeSchoolVM : ViewModelBase
    {
        public ICommand SelectItemCommand { get; set; }
        public ICommand AddItemCommand { get; set; }
        public ICommand EditItemCommand { get; set; }
        public ICommand DeleteItemCommand { get; set; }
        public ICommand ExportStudentsCommand { get; set; }
        public ICommand ImportStudentsCommand { get; set; }
        public ICommand ReportDocxCommand { get; set; }
        public ICommand ReportPDFCommand { get; set; }


        private object _selectedItem;
        public object SelectedItem
        {
            get { return _selectedItem; }
            set
            {
                _selectedItem = value;
                SchoolVM.SetValueIsEnabledItemMenuGroup(this);
                OnPropertyChanged(nameof(SelectedItem));
            }
        }

        private IDialogService _dialogService;
        private ICourseService _courseService;
        private IGroupService _groupService;
        private IStudentService _studentService;
        private ITutorService _tutorService;
        private CSVService _csvService;
        private ICRUDCommandService _courseCRUDCommandService;
        private ICRUDCommandService _groupCRUDCommandService;
        private ICRUDCommandService _studentCRUDCommandService;
        private ICRUDCommandService _tutorCRUDCommandService;

        private IEnumerable<CourseDTO> _coursesDTO;
        public IEnumerable<CourseDTO> CoursesDTO
        {
            get { return _coursesDTO; }
            set
            {
                _coursesDTO = value;
                OnPropertyChanged(nameof(CoursesDTO));
            }
        }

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

        private IEnumerable<StudentDTO> _studentsDTO;
        public IEnumerable<StudentDTO> StudentsDTO
        {
            get { return _studentsDTO; }
            set
            {
                _studentsDTO = value;
                OnPropertyChanged(nameof(StudentsDTO));
            }
        }

        private IEnumerable<TutorDTO> _tutorsDTO;
        public IEnumerable<TutorDTO> TutorsDTO
        {
            get { return _tutorsDTO; }
            set
            {
                _tutorsDTO = value;
                OnPropertyChanged(nameof(TutorsDTO));
            }
        }

        public TreeSchoolVM()
        {
            InitializeInstance();
        }

        private async void InitializeInstance()
        {
            SelectItemCommand = new RelayCommand(SelectItem);
            AddItemCommand = new RelayCommand(AddItem);
            EditItemCommand = new RelayCommand(EditItem);
            DeleteItemCommand = new RelayCommand(DeleteItem);
            ExportStudentsCommand = new RelayCommand(ExportStudents);
            ImportStudentsCommand = new RelayCommand(ImportStudents);
            ReportDocxCommand = new RelayCommand(ReportDocx);
            ReportPDFCommand = new RelayCommand(ReportPDF);


            _dialogService = new DefaultDialogService();
            _courseService = new CourseService(App.EFUnitOfWork);
            _groupService = new GroupService(App.EFUnitOfWork);
            _studentService = new StudentService(App.EFUnitOfWork);
            _tutorService = new TutorService(App.EFUnitOfWork);
            _csvService = new CSVService();

            _courseCRUDCommandService = new CourseCRUDCommandService(_courseService);
            _groupCRUDCommandService = new GroupCRUDCommandService(_groupService, ViewEnum.Tree);
            _studentCRUDCommandService = new StudentCRUDCommandService(_studentService, ViewEnum.Tree);
            _tutorCRUDCommandService = new TutorCRUDCommandService(_tutorService, ViewEnum.Tree);

            CoursesDTO = await _courseService.GetAllCoursesAsync();
        }

        public async Task<IEnumerable<GroupDTO>> GetGroupsByCourseId(int courseId)
        {
            return await _groupService.GetGroupsOfCourseAsync(courseId);
        }

        public async Task<IEnumerable<StudentDTO>> GetStudentsByGroupId(int groupId)
        {
            return await _studentService.GetStudentsOfGroupAsync(groupId);
        }

        public async Task<IEnumerable<TutorDTO>> GetTutorsByGroupId(int groupId)
        {
            return await _tutorService.GetTutorsOfGroupAsync(groupId);
        }

        private async void AddItem(object obj)
        {
            try
            {
                AddChoiseObjectDialog addChoiseObjectDialog = new AddChoiseObjectDialog();

                if (addChoiseObjectDialog.ShowDialog() == true)
                {
                    await AddItemForSelectedEntity(addChoiseObjectDialog.SelectedEntity);
                }

                await Reload();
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
                await EditForSelectedTypeItem(obj);
                await Reload();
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
                await DeleteForSelectedTypeItem(obj);
                await Reload();
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage(ex.Message);
            }
        }

        private async Task Reload()
        {
            CoursesDTO = await _courseService.GetAllCoursesAsync();
        }
        
        private async Task AddItemForSelectedEntity(SchoolEntitiesEnum selectedEntity)
        {
            try
            {
                switch (selectedEntity)
                {
                    case SchoolEntitiesEnum.Course:
                        await _courseCRUDCommandService.AddItemAsync(new CourseDTO());
                        break;
                    case SchoolEntitiesEnum.Group:
                        await _groupCRUDCommandService.AddItemAsync(new GroupDTO());
                        break;
                    case SchoolEntitiesEnum.Student:
                        await _studentCRUDCommandService.AddItemAsync(new StudentDTO());
                        break;
                    case SchoolEntitiesEnum.Tutor:
                        await _tutorCRUDCommandService.AddItemAsync(new TutorDTO());
                        break;
                }
            }
            catch
            {
                throw;
            }
        }

        private async Task EditForSelectedTypeItem(object selectedItem)
        {
            var typeNameOfSelectedItem = selectedItem.GetType().Name;
            try
            {
                switch (typeNameOfSelectedItem)
                {
                    case "CourseDTO":
                        await _courseCRUDCommandService.EditItemAsync(selectedItem as CourseDTO);
                        break;
                    case "GroupDTO":
                        await _groupCRUDCommandService.EditItemAsync(selectedItem as GroupDTO);
                        break;
                    case "StudentDTO":
                        await _studentCRUDCommandService.EditItemAsync(selectedItem as StudentDTO);
                        break;
                    case "TutorDTO":
                        await _tutorCRUDCommandService.EditItemAsync(selectedItem as TutorDTO);
                        break;
                }
                
            }
            catch
            {
                throw;
            }
        }

        private async Task DeleteForSelectedTypeItem(object selectedItem)
        {
            try
            {
                switch (selectedItem.GetType().Name)
                {
                    case "CourseDTO":
                        await _courseCRUDCommandService.DeleteItemAsync(selectedItem as CourseDTO);
                        break;
                    case "GroupDTO":
                        await _groupCRUDCommandService.DeleteItemAsync(selectedItem as GroupDTO);
                        break;
                    case "StudentDTO":
                        await _studentCRUDCommandService.DeleteItemAsync(selectedItem as StudentDTO);
                        break;
                    case "TutorDTO":
                        await _tutorCRUDCommandService.DeleteItemAsync(selectedItem as TutorDTO);
                        break;
                }

            }
            catch
            {
                throw;
            }
        }

        private void SelectItem(object obj)
        {
            if (obj.GetType().Name == "TreeView")
            {
                SelectedItem = (obj as TreeView).SelectedItem;
            }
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

                var selectedGroupDTO = _selectedItem as GroupDTO;
                var students = await _studentService.GetStudentsOfGroupAsync(selectedGroupDTO.GroupId);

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
                var selectedGroupDTO = _selectedItem as GroupDTO;
                var groupId = selectedGroupDTO.GroupId;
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
                await Reload();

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

                var selectedGroupDTO = _selectedItem as GroupDTO;
                var groupId = selectedGroupDTO.GroupId;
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
                var selectedGroupDTO = _selectedItem as GroupDTO;
                var groupId = selectedGroupDTO.GroupId;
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
