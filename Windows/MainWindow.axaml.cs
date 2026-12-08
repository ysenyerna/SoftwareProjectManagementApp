using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace SoftwareProjectManagementApp;

public partial class MainWindow : Window
{
	static MainWindow? _current;

    public MainWindow()
    {
		InitializeComponent();
		_current = this;

		// Initialize the application on the login view
		Content = new ProjectsView();
    }

	public static MainWindow GetCurrent()
	{
		return _current!;
	}
}