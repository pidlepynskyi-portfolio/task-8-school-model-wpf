namespace SchoolApp.Service
{
    public interface IDialogService
    {
        void ShowMessage(string message);
        string FilePath { get; set; }
        bool OpenFileDialog(string filter);
        bool SaveFileDialog(string filter);
    }
}
