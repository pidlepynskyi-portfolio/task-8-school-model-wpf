using SchoolApp.Utilites;
using System.Windows.Input;

namespace SchoolApp.ViewModel
{
    public class SchoolVM : ViewModelBase
    {
        private bool _isEnabledItemMenuGroup;
        public bool IsEnabledItemMenuGroup
        {
            get { return _isEnabledItemMenuGroup; }
            set
            {
                _isEnabledItemMenuGroup = value;
                if (value)
                    SetCommandsForButtonsMenuGroup(CurrentView);

                OnPropertyChanged(nameof(IsEnabledItemMenuGroup));
            }
        }

        public ICommand SelectListViewCommand { get; set; }
        public ICommand SelectTreeViewCommand { get; set; }

        private ICommand _exportStudentsCommands;
        public ICommand ExportStudentsCommand
        {
            get { return _exportStudentsCommands; }
            set { _exportStudentsCommands = value; OnPropertyChanged(nameof(ExportStudentsCommand)); }
        }
        
        private ICommand _importStudentsCommands;
        public ICommand ImportStudentsCommand
        {
            get { return _importStudentsCommands; }
            set { _importStudentsCommands = value; OnPropertyChanged(nameof(ImportStudentsCommand)); }
        }

        private ICommand _reportDocxCommand;
        public ICommand ReportDocxCommand
        {
            get { return _reportDocxCommand; }
            set { _reportDocxCommand = value; OnPropertyChanged(nameof(ReportDocxCommand)); }
        }
        
        private ICommand _reportPDFCommand;
        public ICommand ReportPDFCommand
        {
            get { return _reportPDFCommand; }
            set
            {
                _reportPDFCommand = value;
                OnPropertyChanged(nameof(ReportPDFCommand));
            }
        }

        private static SchoolVM _schoolVM;

        private object _currentView;
        public object CurrentView
        {
            get { return _currentView; }
            set
            {
                _currentView = value;
                SchoolVM.SetValueIsEnabledItemMenuGroup(value);
                
                OnPropertyChanged();
            }
        }

        private object _treeSchoolView;
        public object TreeSchoolView
        {
            get { return _treeSchoolView; }
            set { _treeSchoolView = value; OnPropertyChanged(); }
        }

        public SchoolVM()
        {
            SelectListViewCommand = new RelayCommand(SelectListView);
            SelectTreeViewCommand = new RelayCommand(SelectTreeView);

            _schoolVM = this;

            CurrentView = new CoursesVM();
        }

        public static void SetCurrentViewModel(object viewModel)
        {
            _schoolVM.CurrentView = viewModel;
        }

        private void SelectListView(object obj)
        {
            CurrentView = new CoursesVM();
        }

        private void SelectTreeView(object obj)
        {
            CurrentView = new TreeSchoolVM();
        }

        public static void SetValueIsEnabledItemMenuGroup(object currentVM)
        {
            switch (currentVM.GetType().Name)
            {
                case "GroupsVM":
                    {
                        var groupsVM = currentVM as GroupsVM;
                        if (groupsVM.SelectedGroupDTO != null)
                        {
                            _schoolVM.IsEnabledItemMenuGroup = true;
                        }
                    }
                    break;
                case "StudentsVM":
                    _schoolVM.IsEnabledItemMenuGroup = true;
                    break;
                case "TreeSchoolVM":
                    {
                        var treeSchoolVM = currentVM as TreeSchoolVM;

                        if (treeSchoolVM.SelectedItem != null
                            && treeSchoolVM.SelectedItem.GetType().Name == "GroupDTO")
                        {
                            _schoolVM.IsEnabledItemMenuGroup = true;
                        }
                        else
                        {
                            _schoolVM.IsEnabledItemMenuGroup = false;
                        }
                    }
                    break;
                default:
                    _schoolVM.IsEnabledItemMenuGroup = false;
                    break;
            }
        }

        private void SetCommandsForButtonsMenuGroup(object currentViewModel)
        {
            switch (currentViewModel.GetType().Name)
            {
                case "GroupsVM":
                    {
                        var groupsVM = currentViewModel as GroupsVM;
                        ExportStudentsCommand = groupsVM.ExportStudentsCommand;
                        ImportStudentsCommand = groupsVM.ImportStudentsCommand;
                        ReportDocxCommand = groupsVM.ReportDocxCommand;
                        ReportPDFCommand = groupsVM.ReportPDFCommand;
                    }
                    break;
                case "StudentsVM":
                    {
                        var studentsVM = currentViewModel as StudentsVM;
                        ExportStudentsCommand = studentsVM.ExportStudentsCommand;
                        ImportStudentsCommand = studentsVM.ImportStudentsCommand;
                        ReportDocxCommand = studentsVM.ReportDocxCommand;
                        ReportPDFCommand = studentsVM.ReportPDFCommand;
                    }
                    break;
                case "TreeSchoolVM":
                    {
                        var treeSchoolVM = currentViewModel as TreeSchoolVM;
                        ExportStudentsCommand = treeSchoolVM.ExportStudentsCommand;
                        ImportStudentsCommand = treeSchoolVM.ImportStudentsCommand;
                        ReportDocxCommand = treeSchoolVM.ReportDocxCommand;
                        ReportPDFCommand = treeSchoolVM.ReportPDFCommand;
                    }
                    break;
            }
        }
    }
}
