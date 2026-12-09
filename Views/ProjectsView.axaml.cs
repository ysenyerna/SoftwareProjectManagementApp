using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SoftwareProjectManagementApp.Controls;
using SoftwareProjectManagementApp.ViewModels;

namespace SoftwareProjectManagementApp.Views;

public partial class ProjectsView : UserControl
{
    public ProjectsView()
    {
        InitializeComponent();
		DataContext = new ProjectsViewModel(this);

		// Style the projects tab on the nav bar as the selected tab
		NavBar.ProjectsTab.Classes.Add("TabButtonSelected");

    }

}