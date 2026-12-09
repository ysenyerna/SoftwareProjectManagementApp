using System;
using System.Collections.Generic;
using System.Linq;
using SoftwareProjectManagementApp.Controls;
using SoftwareProjectManagementApp.Models;
using SoftwareProjectManagementApp.Views;

namespace SoftwareProjectManagementApp.ViewModels;

public class ProjectsViewModel
{
	// Binded properties
	private string _searchQuery = "";
	public string SearchQuery { 
		get { return _searchQuery; }
		set { if (value != _searchQuery) { _searchQuery = value;  UpdateProjects(); } }
	}
	private bool _filterOngoing = true;
	public bool FilterOngoing { 
		get { return _filterOngoing;} 
		set { if (value != _filterOngoing) { _filterOngoing = value; UpdateProjects(); }} }
	private bool _filterCancelled = true;
	public bool FilterCancelled { 
		get { return _filterCancelled;} 
		set { if (value != _filterCancelled) { _filterCancelled = value; UpdateProjects(); }} }
	private bool _filterFinished = true;
	public bool FilterFinished { 
		get { return _filterFinished;} 
		set { if (value != _filterFinished) { _filterFinished = value; UpdateProjects(); }} }
	private bool _filterPaused = true;
	public bool FilterPaused { 
		get { return _filterPaused;} 
		set { if (value != _filterPaused) { _filterPaused = value; UpdateProjects(); }} }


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
		var projects = GetProjectsWithFilters();

		// Display projects
		foreach (var project in projects)
		{
			var listItem = new ProjectListItem(project);
			_view.ProjectListContainer.Children.Add(listItem);
		}
	}

	// Returns the list of projects with the current filters applied
	private List<Project> GetProjectsWithFilters()
	{
		using var db = new AppDbContext();
		var projects = db.Projects.ToList();
		var totalProjectCount = projects.Count;

		// Apply search filter
		if (!string.IsNullOrWhiteSpace(SearchQuery))
		{
			projects = projects.Where(p => p.ProjectName.ToLower().Contains(SearchQuery.ToLower())).ToList();
		}

		// Apply status filters
		if (!FilterOngoing)
			projects = projects.Where(p => p.Status != Project.ProjectStatus.Ongoing).ToList();
		if (!FilterCancelled)
			projects = projects.Where(p => p.Status != Project.ProjectStatus.Cancelled).ToList();
		if (!FilterFinished)
			projects = projects.Where(p => p.Status != Project.ProjectStatus.Finished).ToList();
		if (!FilterPaused)
			projects = projects.Where(p => p.Status != Project.ProjectStatus.Paused).ToList();

		// Update project count label
		_view.ProjectCountLabel.Text = $"{projects.Count}/{totalProjectCount} projects displayed";

		return projects.OrderBy(p => p.ProjectName).ToList();
		
	}

}