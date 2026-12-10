using System;
using System.Linq;
using System.Windows.Input;
using SoftwareProjectManagementApp.Models;
using SoftwareProjectManagementApp.Views;

namespace SoftwareProjectManagementApp.ViewModels;

public class LoginViewModel
{
	public required LoginView View;

	// Binded properties
	public string User { get; set; } = "";
	public string Password { get; set; } = "";
	public ICommand AttemptLoginCommand { get; }


	public LoginViewModel()
	{
		AttemptLoginCommand = new RelayCommand(AttemptLogin);
	}

	private void AttemptLogin()
	{
		// Check if the database is valid
		try
		{
			using var db = new AppDbContext();
			db.Users.ToList();
		}
		catch (Exception)
		{
			View.SetErrorMessage("Error: Unable to access database.");
			return;
		}

		// Authenticate the user
		if (!Users.AuthenticateUser(User, Password))
		{
			View.SetErrorMessage("Invalid username or password.");
			return;
		}
		
		// Open the main application
		MainWindow.SwitchToFinancesView();
	}

}