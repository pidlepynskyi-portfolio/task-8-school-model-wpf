using SchoolApp.DTO;
using SchoolApp.Service.CRUDCommand;
using SchoolApp.Service;
using SchoolApp.Utilites;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Input;
using WpfFox;

namespace SchoolApp.ViewModel
{
    public class TutorsVM : ViewModelBase
    {
        private ITutorService _tutorService;
        private IDialogService _dialogService;
        private ICRUDCommandService _CRUDCommandService;
        private int _groupId;

        private List<TutorDTO> _tutorsDTO;
        public List<TutorDTO> TutorsDTO
        {
            get { return _tutorsDTO; }
            set
            {
                _tutorsDTO = value;
                OnPropertyChanged(nameof(TutorsDTO));
            }
        }

        private TutorDTO _selectedTutorDTO;
        public TutorDTO SelectedTutorDTO
        {
            get { return _selectedTutorDTO; }
            set
            {
                _selectedTutorDTO = value;
                OnPropertyChanged(nameof(SelectedTutorDTO));
            }
        }

        public ICommand AddItemCommand { get; set; }
        public ICommand EditItemCommand { get; set; }
        public ICommand DeleteItemCommand { get; set; }

        public TutorsVM(int groupId)
        {
            InitializeInstance(groupId);
        }

        private async void InitializeInstance(int groupId)
        {
            _groupId = groupId;

            AddItemCommand = new RelayCommand(AddItem);
            EditItemCommand = new RelayCommand(EditItem);
            DeleteItemCommand = new RelayCommand(DeleteItem);

            _tutorService = new TutorService(App.EFUnitOfWork);
            _CRUDCommandService = new TutorCRUDCommandService(_tutorService, Utilites.Enums.ViewEnum.List);
            _dialogService = new DefaultDialogService();

            TutorsDTO = await _tutorService.GetTutorsOfGroupAsync(_groupId);
        }

        private async void AddItem(object obj)
        {
            try
            {
                await _CRUDCommandService.AddItemAsync(new TutorDTO() { GroupId = _groupId });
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
                await _CRUDCommandService.EditItemAsync(_selectedTutorDTO);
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
                await _CRUDCommandService.DeleteItemAsync(_selectedTutorDTO);
                await Reload(_groupId);
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage(ex.Message);
            }
        }

        private async Task Reload(int? groupId)
        {
            TutorsDTO = await _tutorService.GetTutorsOfGroupAsync(groupId);
        }
    }
}
