using System;
using System.Linq;
using SoftwareProjectManagementApp.Controls;
using SoftwareProjectManagementApp.Models;
using SoftwareProjectManagementApp.Views;

namespace SoftwareProjectManagementApp.ViewModels;

public class ProjectDetailsViewModel
{
	private readonly ProjectDetailsView _view;
	private readonly Project _project;

	public ProjectDetailsViewModel(ProjectDetailsView view, Project project)
	{
		_project = project;
		_view = view;
		UpdateDetails();

	}


	public void UpdateDetails()
	{
		_view.ProjectNameLabel.Text = _project.ProjectName + " - Details";
		_view.ProjectDescriptionLabel.Text = "Description: " + _project.Description;
		_view.StatusLabel.Text = "Status: " + _project.Status.ToString();

		using var db = new AppDbContext();
		
		var contributions = db.Contributions.ToList().Where(c => c.ProjectId == _project.Id).OrderByDescending(c => c.Date);
		_view.TotalContributionsLabel.Text = "Total Contributions: " + contributions.Count();
		_view.TotalContributorsLabel.Text = "Total Contributors: " + contributions.Select(c => c.DeveloperId).Distinct().Count();

		// Create contribution list
		_view.ContributionsListContainer.Children.Clear();
		foreach (var con in contributions)
		{
			var dev = db.Developers.ToList().FirstOrDefault(d => d.Id == con.DeveloperId);
			if (dev is null)
				continue;

			var item = new ContributionListItem();
			item.ContributorNameLabel.Text = dev.Name;
			item.EmailLabel.Text = dev.Email;
			item.DateLabel.Text = con.Date.ToString("MM/dd/yy");
			_view.ContributionsListContainer.Children.Add(item);
		}

		// Create financial records list
		var financialRecords = db.FinancialAllocations.ToList().Where(r => r.ProjectId == _project.Id).OrderByDescending(r => r.Date);
		_view.FinancialRecordsListContainer.Children.Clear();
		foreach (var record in financialRecords)
		{
			var item = new FinancialAllocationListItem();
			item.AmountLabel.Text = record.Amount.ToString("C");
			item.DateLabel.Text = record.Date.ToString("MM/dd/yy");
			_view.FinancialRecordsListContainer.Children.Add(item);
		}
		_view.TotalMoneyLabel.Text = $"Total Money Allocated: {financialRecords.Sum(c => c.Amount):C}";

	}
	
}