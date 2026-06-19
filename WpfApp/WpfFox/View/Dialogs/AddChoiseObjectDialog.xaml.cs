using SchoolApp.Utilites.Enums;
using System.Windows;

namespace SchoolApp.View.Dialogs
{
    /// <summary>
    /// Interaction logic for AddChoiseObjectDialog.xaml
    /// </summary>
    public partial class AddChoiseObjectDialog : Window
    {
        public SchoolEntitiesEnum SelectedEntity { get; set; }

        public AddChoiseObjectDialog()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void BtnOKClick(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }
    }
}
