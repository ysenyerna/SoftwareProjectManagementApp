using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SoftwareProjectManagementApp.Controls;

namespace SoftwareProjectManagementApp.Views;

public partial class ProjectsView : UserControl
{
    public ProjectsView()
    {
        InitializeComponent();

		// Style the projects tab on the nav bar as the selected tab
		NavBar.ProjectsTab.Classes.Add("TabButtonSelected");

		// Fill with placeholder projects... 
		for (int i = 0; i < 20; i++)
		{
			var p = new ProjectListItem();
			ProjectListContainer.Children.Add(p);
		}
    }
}