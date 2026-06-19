using SchoolApp.DTO;
using SchoolApp.Service;
using SchoolApp.Service.CRUDCommand;
using SchoolApp.Utilites;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Input;
using WpfFox;

namespace SchoolApp.ViewModel
{
    public class CoursesVM : ViewModelBase
    {
        private ICourseService _courseService;
        private IDialogService _dialogService;
        private ICRUDCommandService _CRUDCommandService;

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

        private CourseDTO _selectedCourseDTO;
        public CourseDTO SelectedCourseDTO
        {
            get { return _selectedCourseDTO; }
            set
            {
                _selectedCourseDTO = value;
                OnPropertyChanged(nameof(SelectedCourseDTO));
            }
        }

        public ICommand ShowGroupsCommand { get; set; }
        public ICommand AddItemCommand { get; set; }
        public ICommand EditItemCommand { get; set; }
        public ICommand DeleteItemCommand { get; set; }

        public CoursesVM()
        {
            InitializeInstance();
        }

        private async void InitializeInstance()
        {
            ShowGroupsCommand = new RelayCommand(ShowGroups);
            AddItemCommand = new RelayCommand(AddItem);
            EditItemCommand = new RelayCommand(EditItem);
            DeleteItemCommand = new RelayCommand(DeleteItem);

            _dialogService = new DefaultDialogService();
            _courseService = new CourseService(App.EFUnitOfWork);
            _CRUDCommandService = new CourseCRUDCommandService(_courseService);

            await LoadData();
        }

        private void ShowGroups(object obj)
        {
            SchoolVM.SetCurrentViewModel(new GroupsVM(_selectedCourseDTO.CourseId));
        }

        private async void AddItem(object obj)
        {
            try
            {
                await _CRUDCommandService.AddItemAsync(new CourseDTO());
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage(ex.Message);
            }

            await Reload();
        }

        private async void EditItem(object obj)
        {
            try
            {
                await _CRUDCommandService.EditItemAsync(_selectedCourseDTO);
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage(ex.Message);
            }

            await Reload();
        }

        private async void DeleteItem(object obj)
        {
            try
            {
                await _CRUDCommandService.DeleteItemAsync(_selectedCourseDTO);
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage(ex.Message);
            }

            await Reload();
        }

        private async Task LoadData()
        {
            try
            {
                CoursesDTO = await _courseService.GetAllCoursesAsync();
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage(ex.Message);
            }
        }

        private async Task Reload()
        {
            await LoadData();
        }
    }
}
