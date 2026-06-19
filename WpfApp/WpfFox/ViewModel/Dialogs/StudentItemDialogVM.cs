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
    public class StudentItemDialogVM : ViewModelBase
    {
        public ICommand SelectGroupCommand { get; set; }

        private IGroupService _groupService;

        private StudentDTO _student;
        public StudentDTO Student
        {
            get { return _student; }
            set { _student = value; OnPropertyChanged(); }
        }

        private IEnumerable<GroupDTO> _groups;
        public IEnumerable<GroupDTO> Groups
        {
            get { return _groups; }
            set { _groups = value; OnPropertyChanged(); }
        }

        private GroupDTO _selectedGroup;
        public GroupDTO SelectedGroup
        {
            get { return _selectedGroup; }
            set { _selectedGroup = value; OnPropertyChanged(); }
        }

        public StudentItemDialogVM() { }
        public StudentItemDialogVM(StudentDTO student)
        {
            if (student == null) throw new ArgumentNullException(nameof(student));

            _student = student;
        }
        public StudentItemDialogVM(StudentDTO student, ItemDialogCRUDEnum itemDialogCRUDEnum, ViewEnum viewEnum)
            : this(student)
        {
            if (itemDialogCRUDEnum == ItemDialogCRUDEnum.Add && viewEnum == ViewEnum.Tree)
            {
                InitializeListCourses();
                SelectGroupCommand = new RelayCommand(SelectGroup);
            }
        }

        private async void InitializeListCourses()
        {
            _groupService = new GroupService(App.EFUnitOfWork);
            Groups = await _groupService.GetAllGroupsAsync();
        }

        private void SelectGroup(object obj)
        {
            Student.GroupId = SelectedGroup.GroupId;
        }
    }
}
