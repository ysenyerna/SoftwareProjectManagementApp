using Avalonia.Controls;
using SoftwareProjectManagementApp.ViewModels;

namespace SoftwareProjectManagementApp.Views;

public partial class LoginView : UserControl
{
    public LoginView()
    {
        InitializeComponent();

		// Initialize view model
		DataContext = new LoginViewModel() { View = this };
	

    }

	public void SetErrorMessage(string msg)
	{
		ErrorMessage.Text = msg;
	}
}