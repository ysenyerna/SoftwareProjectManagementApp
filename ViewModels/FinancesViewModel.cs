using System;
using System.Collections.Generic;
using System.Linq;
using SoftwareProjectManagementApp.Controls;
using SoftwareProjectManagementApp.Models;
using SoftwareProjectManagementApp.Views;

namespace SoftwareProjectManagementApp.ViewModels;

public class FinancesViewModel
{

	// Binded properties
	private string _searchQuery = "";
	public string SearchQuery { 
		get { return _searchQuery; }
		set { if (value != _searchQuery) { _searchQuery = value;  UpdateDonations(); } } }

	private string _minAmountFilter = "";
	public string MinAmountFilter {
		get { return _minAmountFilter; }
		set { if (value != _minAmountFilter) { _minAmountFilter = value; MinAmountChanged(); } } }

	private string _maxAmountFilter = "";
	public string MaxAmountFilter {
		get { return _maxAmountFilter; }
		set { if (value != _maxAmountFilter) { _maxAmountFilter = value; MaxAmountChanged(); } } }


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

	float prevMinAmount = 0;
	private void MinAmountChanged()
	{
		if (string.IsNullOrWhiteSpace(MinAmountFilter))
		{
			prevMinAmount = 0;
			return;
		}
		if (float.TryParse(MinAmountFilter, out var num))
		{
			prevMinAmount = num;
		}
		else
		{
			MinAmountFilter = prevMinAmount.ToString();
			_view.MinAmountInput.Text = MinAmountFilter;
		}
		UpdateDonations();
	}

	float prevMaxAmount = 0;
	private void MaxAmountChanged()
	{
		if (string.IsNullOrWhiteSpace(MaxAmountFilter))
		{
			prevMaxAmount = 0;
			return;
		}
		if (float.TryParse(MaxAmountFilter, out var num))
		{
			prevMaxAmount = num;
		}
		else
		{
			MaxAmountFilter = prevMaxAmount.ToString();
			_view.MaxAmountInput.Text = MaxAmountFilter;
		}
		UpdateDonations();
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
		var totalDonationCount = donations.Count;

		// Apply search filter
		if (!string.IsNullOrWhiteSpace(SearchQuery))
		{
			donations = donations.Where(d => d.DonorName.ToLower().Contains(SearchQuery.ToLower())).ToList();
		}

		// Apply amount filters
		if (prevMinAmount > 0)
			donations = donations.Where(d => d.Amount > prevMinAmount).ToList();
		if (prevMaxAmount > 0)
			donations = donations.Where(d => d.Amount < prevMaxAmount).ToList();

		// Update donation count label
		_view.DonationCountLabel.Text = $"{donations.Count}/{totalDonationCount} donations displayed";

		return donations.OrderByDescending(d => d.Date).ToList();
	}
}