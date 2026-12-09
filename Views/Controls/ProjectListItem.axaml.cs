using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace SoftwareProjectManagementApp.Controls;

public partial class ProjectListItem : UserControl
{
    public ProjectListItem()
    {
        InitializeComponent();
    }

	private void OnClick(object? sender, RoutedEventArgs e)
	{
		MainWindow.SwitchToProjectDetailsView();
	}
}