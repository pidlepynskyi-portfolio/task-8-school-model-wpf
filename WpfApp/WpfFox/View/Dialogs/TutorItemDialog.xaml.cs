using SchoolApp.DTO;
using SchoolApp.Utilites.Enums;
using SchoolApp.ViewModel.Dialogs;
using System.Windows;

namespace SchoolApp.View.Dialogs
{
    /// <summary>
    /// Interaction logic for TutorItemDialog.xaml
    /// </summary>
    public partial class TutorItemDialog : Window
    {
        private string _addDescriptionText = "Input data in boxes for adding new tutor!";
        private string _editDescriptionText = "Edit data in boxes for changing selected tutor!";
        private string _deleteDescriptionText = "Delete selected tutor!";

        private string _btnAddTextContent = "Add";
        private string _btnEditTextContent = "Edit";
        private string _btnDeleteTextContent = "Delete";

        public TutorDTO Tutor { get; set; }
        public TutorItemDialog(TutorDTO tutorDTO, ItemDialogCRUDEnum itemDialogCRUDEnum, ViewEnum viewEnum)
        {
            InitializeComponent();

            Tutor = tutorDTO;

            DefineDataContext(itemDialogCRUDEnum, viewEnum);
            DefineDescriptionTextForDialog(itemDialogCRUDEnum);
            DefineTextContentForBtnCRUD(itemDialogCRUDEnum);
            DefineVisibilityRowCourse(itemDialogCRUDEnum, viewEnum);
        }

        private void CRUDClick(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }

        private void DefineDataContext(ItemDialogCRUDEnum itemDialogCRUDEnum, ViewEnum viewEnum)
        {
            if (itemDialogCRUDEnum == ItemDialogCRUDEnum.Add && viewEnum == ViewEnum.Tree)
            {
                DataContext = new TutorItemDialogVM(Tutor, itemDialogCRUDEnum, viewEnum);
            }
            else
            {
                DataContext = new TutorItemDialogVM(Tutor);
            }
        }

        private void DefineTextContentForBtnCRUD(ItemDialogCRUDEnum itemDialogCRUDEnum)
        {
            switch (itemDialogCRUDEnum)
            {
                case ItemDialogCRUDEnum.Add:
                    this.btOK.Content = _btnAddTextContent;
                    break;
                case ItemDialogCRUDEnum.Edit:
                    this.btOK.Content = _btnEditTextContent;
                    break;
                case ItemDialogCRUDEnum.Delete:
                    this.btOK.Content = _btnDeleteTextContent;
                    break;
                default:
                    this.btOK.Content = "OK";
                    break;
            }
        }

        private void DefineDescriptionTextForDialog(ItemDialogCRUDEnum itemDialogCRUDEnum)
        {
            switch (itemDialogCRUDEnum)
            {
                case ItemDialogCRUDEnum.Add:
                    this.txtblDescriptionDialog.Text = _addDescriptionText;
                    break;
                case ItemDialogCRUDEnum.Edit:
                    this.txtblDescriptionDialog.Text = _editDescriptionText;
                    break;
                case ItemDialogCRUDEnum.Delete:
                    this.txtblDescriptionDialog.Text = _deleteDescriptionText;
                    break;
            }
        }

        private void DefineVisibilityRowCourse(ItemDialogCRUDEnum itemDialogCRUDEnum, ViewEnum viewEnum)
        {
            if (itemDialogCRUDEnum == ItemDialogCRUDEnum.Add && viewEnum == ViewEnum.Tree)
            {
                txtblHeadGroups.Visibility = Visibility.Visible;
                cbGroups.Visibility = Visibility.Visible;
            }
        }
    }
}
