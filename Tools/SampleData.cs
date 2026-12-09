using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SoftwareProjectManagementApp.Models;

// Class that fills the database with sample data, used for testing
public static class SampleData
{
	public static void CreateSampleData()
	{
		// Clear existing data
		using var db = new AppDbContext();
		db.Projects.ExecuteDelete();
		db.Developers.ExecuteDelete();
		db.Contributions.ExecuteDelete();
		db.SaveChanges();

		// Create developers
		var developers = new List<Developer>()
		{
			new() { Name = "Alex Morgan", Email = "alex.morgan@example.com" },
			new() { Name = "Priya Shah", Email = "priya.shah@example.com" },
			new() { Name = "Jordan Lee", Email = "jordan.lee@example.com" }
		};
		db.AddRange(developers);
		db.SaveChanges();
		var dev1 = db.Developers.ToList()[0];
		var dev2 = db.Developers.ToList()[1];
		var dev3 = db.Developers.ToList()[2];

		// Create projects and contributions
		var projects = new List<Project>
		{
			new() { ProjectName = "Community Garden App",
				Description = "A web app for coordinating community garden plots, events, and volunteer schedules.",
				Status = Project.ProjectStatus.Ongoing,
				Contributions = [ 	new Contribution { Date = new DateTime(2026, 3, 4), DeveloperId = dev1.Id }, 
									new Contribution { Date = new DateTime(2026, 3, 8), DeveloperId = dev2.Id } ]
			},
			new() { ProjectName = "Open Data Dashboard",
				Description = "A dashboard that helps residents explore public data through charts and searchable reports.",
				Status = Project.ProjectStatus.Finished,
				Contributions = [ 	new Contribution { Date = new DateTime(2026, 3, 12), DeveloperId = dev1.Id },
									new Contribution { Date = new DateTime(2026, 3, 15), DeveloperId = dev3.Id } ] }
		};

		db.Projects.AddRange(projects);
		db.SaveChanges();

	}

	public static void DisplayDataToConsole()
	{
		using var db = new AppDbContext();
		foreach (var project in db.Projects.ToList())
		{
			Console.WriteLine("\nProject: " + project.ProjectName);
			Console.WriteLine("Description: " + project.Description);
			Console.WriteLine("Status: " + project.Status.ToString());
			var devs = db.Developers.ToList();
			foreach (var con in db.Contributions.ToList().Where(c => c.ProjectId == project.Id))
			{
				var dev = devs.Find(d => d.Id == con.DeveloperId)!;
				Console.WriteLine("Contribution by: " + dev.Name + " on " + con.Date.ToString("MM/dd/yy"));
			}
		}

	}
}