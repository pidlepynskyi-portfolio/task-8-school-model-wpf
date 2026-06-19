using SchoolApp.DTO;
using SchoolApp.Utilites.Enums;
using SchoolApp.ViewModel.Dialogs;
using System.Windows;

namespace SchoolApp.View
{
    /// <summary>
    /// Interaction logic for StudentItemDialog.xaml
    /// </summary>
    public partial class StudentItemDialog : Window
    {
        private string _addDescriptionText = "Input data in boxes for adding new student!";
        private string _editDescriptionText = "Edit data in boxes for changing selected student!";
        private string _deleteDescriptionText = "Delete selected student!";

        private string _btnAddTextContent = "Add";
        private string _btnEditTextContent = "Edit";
        private string _btnDeleteTextContent = "Delete";

        public StudentDTO Student { get; set; }

        public StudentItemDialog(StudentDTO studentDTO, ItemDialogCRUDEnum itemDialogCRUDEnum, ViewEnum viewEnum)
        {
            InitializeComponent();

            Student = studentDTO;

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
                DataContext = new StudentItemDialogVM(Student, itemDialogCRUDEnum, viewEnum);
            }
            else
            {
                DataContext = new StudentItemDialogVM(Student);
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
