using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SoftwareProjectManagementApp.Controls;

namespace SoftwareProjectManagementApp.Views;

public partial class FinancesView : UserControl
{
    public FinancesView()
    {
        InitializeComponent();

		// Style the finances tab on the nav bar as the selected tab
		NavBar.FinancesTab.Classes.Add("TabButtonSelected");

		// Fill with placeholder donations... 
		for (int i = 0; i < 20; i++)
		{
			var p = new DonationListItem();
			DonationListContainer.Children.Add(p);
		}
    }
}