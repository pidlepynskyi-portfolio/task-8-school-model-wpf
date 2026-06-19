using SchoolApp.DTO;
using SchoolApp.Service;
using SchoolApp.Utilites;
using SchoolApp.Utilites.Enums;
using System;
using System.Collections.Generic;
using System.Windows.Input;
using WpfFox;

namespace SchoolApp.ViewModel.Dialogs
{
    public class GroupItemDialogVM : ViewModelBase
    {
        public ICommand SelectCourseCommand { get; set; }

        private ICourseService _courseService;

        private GroupDTO _group;
        public GroupDTO Group
        {
            get { return _group; }
            set { _group = value; OnPropertyChanged(); }
        }

        private IEnumerable<CourseDTO> _courses;
        public IEnumerable<CourseDTO> Courses
        {
            get { return _courses; }
            set { _courses = value; OnPropertyChanged(); }
        }

        private CourseDTO _selectedCourse;
        public CourseDTO SelectedCourse
        {
            get { return _selectedCourse; }
            set { _selectedCourse = value; OnPropertyChanged(); }
        }

        public GroupItemDialogVM() { }
        public GroupItemDialogVM(GroupDTO group)
        {
            if (group == null) throw new ArgumentNullException(nameof(group));

            _group = group;
        }
        public GroupItemDialogVM(GroupDTO group, ItemDialogCRUDEnum itemDialogCRUDEnum, ViewEnum viewEnum)
            : this(group)
        {
            if (itemDialogCRUDEnum == ItemDialogCRUDEnum.Add && viewEnum == ViewEnum.Tree)
            {
                InitializeListCourses();
                SelectCourseCommand = new RelayCommand(SelectCourse);
            }
        }

        private async void InitializeListCourses()
        {
            _courseService = new CourseService(App.EFUnitOfWork);
            Courses = await _courseService.GetAllCoursesAsync();
        }

        private void SelectCourse(object obj)
        {
            Group.CourseId = SelectedCourse.CourseId;
        }
    }
}
