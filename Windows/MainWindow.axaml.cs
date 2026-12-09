using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SoftwareProjectManagementApp.Models;
using SoftwareProjectManagementApp.Views;

namespace SoftwareProjectManagementApp;

public partial class MainWindow : Window
{
	static MainWindow? _current;

    public MainWindow()
    {
		InitializeComponent();
		_current = this;

		// Initialize the application on the login view
		Content = new ProjectDetailsView();
    }

	public static MainWindow GetCurrent()
	{
		return _current!;
	}


	public static void SwitchToFinancesView()
	{
		if (Users.IsUserAuthorized())
		{
			GetCurrent().Content = new FinancesView();
		}
		else
		{
			GetCurrent().Content = new LoginView();
		}
	}

	public static void SwitchToProjectsView()
	{
		if (Users.IsUserAuthorized())
		{
			GetCurrent().Content = new ProjectsView();
		}
		else
		{
			GetCurrent().Content = new LoginView();
		}
	}

	public static void SwitchToProjectDetailsView()
	{
		if (Users.IsUserAuthorized())
		{
			GetCurrent().Content = new ProjectDetailsView();
		}
		else
		{
			GetCurrent().Content = new LoginView();
		}
	}

}