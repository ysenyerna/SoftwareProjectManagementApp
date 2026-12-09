using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using SoftwareProjectManagementApp.Models;

namespace SoftwareProjectManagementApp.Controls;

public partial class ProjectListItem : UserControl
{
	public Project? project;
    public ProjectListItem() { }

	public ProjectListItem(Project project)
	{
		InitializeComponent();
		this.project = project;
		ProjectNameLabel.Text = project.ProjectName;
		StatusLabel.Text = "Status: " + project.Status.ToString();
	}

	private void OnClick(object? sender, RoutedEventArgs e)
	{
		MainWindow.SwitchToProjectDetailsView(project!);
	}
}