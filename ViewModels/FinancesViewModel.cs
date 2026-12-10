using System;
using System.Collections.Generic;
using System.Linq;
using SoftwareProjectManagementApp.Controls;
using SoftwareProjectManagementApp.Models;
using SoftwareProjectManagementApp.Views;

namespace SoftwareProjectManagementApp.ViewModels;

public class FinancesViewModel
{
	private readonly FinancesView _view;

	public FinancesViewModel(FinancesView view)
	{
		_view = view;
		UpdateDonations();
		CalculateFinancialValues();

	}
	

	private void UpdateDonations()
	{
		_view.DonationListContainer.Children.Clear();

		var donations = GetDonationsWithFilters();

		foreach (var donation in donations)
		{
			var item = new DonationListItem();
			item.DonationLabel.Text = $"{donation.Date:MM/dd/yy} | {donation.DonorName}";
			item.AmountLabel.Text = $"{donation.Amount:C}";
			_view.DonationListContainer.Children.Add(item);
		}


	}

	// Calculates the financial values displayed at the top of the view
	private void CalculateFinancialValues()
	{
		using var db = new AppDbContext();
		var donations = db.Donations.ToList();
		var allocations = db.FinancialAllocations.ToList();

		// Total earned this month
		var incomeThisMonth = donations.Where(d => d.Date.Month == DateTime.Today.Month).Sum(d => d.Amount);
		_view.IncomeThisMonthLabel.Text = $"{incomeThisMonth:C}";

		// Total amount allocated
		var totalAllocated = allocations.Sum(a => a.Amount);
		_view.TotalAllocatedLabel.Text = $"{totalAllocated:C}";

		// Available funds
		var availableFunds = donations.Sum(d => d.Amount) - totalAllocated;
		_view.AvailableFundsLabel.Text = $"{availableFunds:C}";
	}

	// Returns a list of donations with the current filters applied
	private List<Donation> GetDonationsWithFilters()
	{
		using var db = new AppDbContext();
		var donations = db.Donations.ToList();

		// Apply filters


		return donations.OrderByDescending(d => d.Date).ToList();
	}
}