using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace SoftwareProjectManagementApp.Views;

public partial class ProjectDetailsView : UserControl
{
    public ProjectDetailsView()
    {
        InitializeComponent();

		// Style the projects tab on the nav bar as the selected tab
		NavBar.ProjectsTab.Classes.Add("TabButtonSelected");

    }
}