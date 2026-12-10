using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SoftwareProjectManagementApp.Controls;
using SoftwareProjectManagementApp.ViewModels;

namespace SoftwareProjectManagementApp.Views;

public partial class FinancesView : UserControl
{
    public FinancesView()
    {
        InitializeComponent();
		DataContext = new FinancesViewModel(this);

		// Style the finances tab on the nav bar as the selected tab
		NavBar.FinancesTab.Classes.Add("TabButtonSelected");

    }
}