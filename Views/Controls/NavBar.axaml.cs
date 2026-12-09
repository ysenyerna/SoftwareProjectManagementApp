
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace SoftwareProjectManagementApp.Controls;

public partial class NavBar : UserControl
{
    public NavBar()
    {
        InitializeComponent();
    }

	private void OnFinancesTabClicked(object? sender, RoutedEventArgs e)
	{
		MainWindow.SwitchToFinancesView();
	}

	private void OnProjectsTabClicked(object? sender, RoutedEventArgs e)
	{
		MainWindow.SwitchToProjectsView();
	}
}