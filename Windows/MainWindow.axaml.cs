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

		// Generate sample data for testing
		//SampleData.CreateSampleData();
		//SampleData.DisplayDataToConsole();

		// TEMP: Log in the user automatically for testing
		//Users.CurrentUser = new User() { Username = "test user", PasswordHash = [], PasswordSalt = [] };

		// Initialize the application
		SwitchToFinancesView();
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

	public static void SwitchToProjectDetailsView(Project project)
	{
		if (Users.IsUserAuthorized())
		{
			GetCurrent().Content = new ProjectDetailsView(project);
		}
		else
		{
			GetCurrent().Content = new LoginView();
		}
	}

	// Signs out of the current session and goes to log in view
	public static void SignOut()
	{
		Users.SignOut();
		GetCurrent().Content = new LoginView();
	}

}