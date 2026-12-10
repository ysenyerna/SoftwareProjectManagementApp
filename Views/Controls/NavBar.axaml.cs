
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using SoftwareProjectManagementApp.Models;

namespace SoftwareProjectManagementApp.Controls;

public partial class NavBar : UserControl
{
    public NavBar()
    {
        InitializeComponent();

		UsernameDisplay.Text = Users.CurrentUser!.Username;
    }

	private void OnFinancesTabClicked(object? sender, RoutedEventArgs e)
	{
		MainWindow.SwitchToFinancesView();
	}

	private void OnProjectsTabClicked(object? sender, RoutedEventArgs e)
	{
		MainWindow.SwitchToProjectsView();
	}

	private void OnSignOutClicked(object? sender, RoutedEventArgs e)
	{
		MainWindow.SignOut();
	}
}