using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SoftwareProjectManagementApp.Models;
using SoftwareProjectManagementApp.ViewModels;

namespace SoftwareProjectManagementApp.Views;

public partial class ProjectDetailsView : UserControl
{
	public ProjectDetailsView() {}
    public ProjectDetailsView(Project project)
    {
        InitializeComponent();
		DataContext = new ProjectDetailsViewModel(this, project);

		// Style the projects tab on the nav bar as the selected tab
		NavBar.ProjectsTab.Classes.Add("TabButtonSelected");
		
    }
}