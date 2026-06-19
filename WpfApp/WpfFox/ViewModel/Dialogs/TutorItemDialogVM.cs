using SchoolApp.DTO;
using SchoolApp.Service;
using SchoolApp.Utilites.Enums;
using SchoolApp.Utilites;
using System;
using System.Collections.Generic;
using System.Windows.Input;
using WpfFox;

namespace SchoolApp.ViewModel.Dialogs
{
    public class TutorItemDialogVM : ViewModelBase
    {
        public ICommand SelectGroupCommand { get; set; }

        private IGroupService _groupService;

        private TutorDTO _tutor;
        public TutorDTO Tutor
        {
            get { return _tutor; }
            set { _tutor = value; OnPropertyChanged(); }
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

        public TutorItemDialogVM() { }
        public TutorItemDialogVM(TutorDTO tutor)
        {
            if (tutor == null) throw new ArgumentNullException(nameof(tutor));

            _tutor = tutor;
        }
        public TutorItemDialogVM(TutorDTO tutor, ItemDialogCRUDEnum itemDialogCRUDEnum, ViewEnum viewEnum)
            : this(tutor)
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
            Tutor.GroupId = SelectedGroup.GroupId;
        }
    }
}
