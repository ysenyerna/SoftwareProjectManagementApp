using System;
using System.Linq;
using SoftwareProjectManagementApp.Controls;
using SoftwareProjectManagementApp.Models;
using SoftwareProjectManagementApp.Views;

namespace SoftwareProjectManagementApp.ViewModels;

public class ProjectsViewModel
{
	private readonly ProjectsView _view;

	public ProjectsViewModel(ProjectsView view)
	{
		_view = view;
		UpdateProjects();
	}

	public void UpdateProjects()
	{
		// Clear diplayed projects
		_view.ProjectListContainer.Children.Clear();

		// Get projects
		using var db = new AppDbContext();
		var projects = db.Projects.ToList();

		// Display projects
		foreach (var project in projects)
		{
			var listItem = new ProjectListItem(project);
			_view.ProjectListContainer.Children.Add(listItem);
		}
	}

	
}