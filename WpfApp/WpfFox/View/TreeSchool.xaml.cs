using SchoolApp.DTO;
using SchoolApp.Utilites;
using SchoolApp.ViewModel;
using System.Windows;
using System.Windows.Controls;

namespace SchoolApp.View
{
    /// <summary>
    /// Interaction logic for TreeSchool.xaml
    /// </summary>
    public partial class TreeSchool : UserControl
    {
        public TreeSchool()
        {
            InitializeComponent();
        }

        private async void OnExpanded(object sender, RoutedEventArgs e)
        {
            TreeViewItem treeViewItem = e.OriginalSource as TreeViewItem;
            var treeScoolVM = DataContext as TreeSchoolVM;

            if (treeViewItem.Header.GetType().Name == "CourseDTO")
            {
                var course = treeViewItem.Header as CourseDTO;
                int courseId = course.CourseId;

                var groups = await treeScoolVM.GetGroupsByCourseId(courseId);

                treeViewItem.ItemsSource = groups;
            }
            else if (treeViewItem.Header.GetType().Name == "HeaderForTreeItemGroup")
            {
                var headerTreeViewItem = treeViewItem.Header as HeaderForTreeItemGroup;
                int groupId = headerTreeViewItem.GroupId;

                if (headerTreeViewItem.Header == "Students")
                {
                    treeViewItem.ItemsSource = await treeScoolVM.GetStudentsByGroupId(groupId);
                }
                else if (headerTreeViewItem.Header == "Tutors")
                {
                    treeViewItem.ItemsSource = await treeScoolVM.GetTutorsByGroupId(groupId);
                }
            }
        }
    }
}
