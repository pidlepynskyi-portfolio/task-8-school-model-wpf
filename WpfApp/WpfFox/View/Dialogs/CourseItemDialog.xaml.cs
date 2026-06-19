using SchoolApp.DTO;
using SchoolApp.Utilites.Enums;
using System.Windows;

namespace SchoolApp.View
{
    /// <summary>
    /// Interaction logic for ItemDialog.xaml
    /// </summary>
    public partial class CourseItemDialog : Window
    {
        private string _addDescriptionText = "Input data in boxes for adding new course!";
        private string _editDescriptionText = "Edit data in boxes for changing selected course!";
        private string _deleteDescriptionText = "Delete selected course!";

        private string _btnAddTextContent = "Add";
        private string _btnEditTextContent = "Edit";
        private string _btnDeleteTextContent = "Delete";

        public CourseDTO Course { get; set; }

        public CourseItemDialog(CourseDTO courseDTO, ItemDialogCRUDEnum itemDialogCRUDEnum)
        {
            InitializeComponent();

            Course = courseDTO;
            DataContext = Course;

            DefineDescriptionTextForDialog(itemDialogCRUDEnum);
            DefineTextContentForBtnCRUD(itemDialogCRUDEnum);
        }

        private void CRUDClick(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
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
    }
}
