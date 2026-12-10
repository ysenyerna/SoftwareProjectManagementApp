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
		db.Donations.ExecuteDelete();
		db.FinancialAllocations.ExecuteDelete();
		db.SaveChanges();

		// Create sample developers
		var developers = new List<Developer>()
		{
			new() { Name = "Maya Chen", Email = "maya.chen@example.com" },
			new() { Name = "Ethan Brooks", Email = "ethan.brooks@example.com" },
			new() { Name = "Sofia Rivera", Email = "sofia.rivera@example.com" },
			new() { Name = "Noah Patel", Email = "noah.patel@example.com" },
			new() { Name = "Amara Johnson", Email = "amara.johnson@example.com" },
			new() { Name = "Lucas Kim", Email = "lucas.kim@example.com" },
			new() { Name = "Isabella Nguyen", Email = "isabella.nguyen@example.com" },
			new() { Name = "Mateo Garcia", Email = "mateo.garcia@example.com" },
			new() { Name = "Ava Thompson", Email = "ava.thompson@example.com" },
			new() { Name = "Ravi Desai", Email = "ravi.desai@example.com" },
			new() { Name = "Zoe Martin", Email = "zoe.martin@example.com" },
			new() { Name = "Owen Clarke", Email = "owen.clarke@example.com" },
			new() { Name = "Leila Hassan", Email = "leila.hassan@example.com" },
			new() { Name = "Theo Bennett", Email = "theo.bennett@example.com" },
			new() { Name = "Nina Park", Email = "nina.park@example.com" },
		};

		db.AddRange(developers);
		db.SaveChanges();

		// Create sample projects
		var projects = new List<Project>
		{
			new() { ProjectName = "TaskFlow Planner",
				Description = "A web app for organizing team tasks, setting deadlines, and tracking project progress.",
				Status = Project.ProjectStatus.Ongoing,
			},
			new() { ProjectName = "Recipe Finder",
				Description = "A mobile app that lets users search recipes by ingredients, dietary preferences, and cooking time.",
				Status = Project.ProjectStatus.Finished,
			},
			new() { ProjectName = "Smart Budget Tracker",
				Description = "A personal finance app for categorizing expenses, setting budgets, and viewing spending trends.",
				Status = Project.ProjectStatus.Ongoing,
			},
			new() { ProjectName = "Library Seat Booking",
				Description = "A booking system that helps students find and reserve available study spaces.",
				Status = Project.ProjectStatus.Paused,
			},
			new() { ProjectName = "Local Event Hub",
				Description = "A platform for discovering nearby events, saving favorites, and sharing event details.",
				Status = Project.ProjectStatus.Ongoing,
			},
			new() { ProjectName = "Fitness Progress Log",
				Description = "A mobile app for recording workouts, tracking fitness goals, and reviewing progress over time.",
				Status = Project.ProjectStatus.Finished,
			},
			new() { ProjectName = "Inventory Monitor",
				Description = "A small-business tool for managing stock levels, tracking incoming orders, and flagging low inventory.",
				Status = Project.ProjectStatus.Cancelled,
			},
			new() { ProjectName = "Study Group Scheduler",
				Description = "A scheduling app that helps students coordinate study sessions and share notes with their group.",
				Status = Project.ProjectStatus.Paused,
			},
		};

		db.Projects.AddRange(projects);
		db.SaveChanges();

		// Create sample donations
		var donations = new List<Donation>
		{
			new() { DonorName = "Avery Wilson", Amount = 25, Date = new (2026, 8, 2) },
			new() { DonorName = "Priya Nair", Amount = 50, Date = new (2026, 8, 7) },
			new() { DonorName = "Marcus Reed", Amount = 15, Date = new (2026, 8, 12) },
			new() { DonorName = "Elena Torres", Amount = 100, Date = new (2026, 8, 18) },
			new() { DonorName = "Samir Khan", Amount = 30, Date = new (2026, 8, 25) },
			new() { DonorName = "Chloe Bennett", Amount = 20, Date = new (2026, 9, 3) },
			new() { DonorName = "Daniel Kim", Amount = 75, Date = new (2026, 9, 8) },
			new() { DonorName = "Fatima Ali", Amount = 40, Date = new (2026, 9, 14) },
			new() { DonorName = "Leo Martinez", Amount = 10, Date = new (2026, 9, 21) },
			new() { DonorName = "Grace Chen", Amount = 60, Date = new (2026, 9, 28) },
			new() { DonorName = "Owen Brooks", Amount = 35, Date = new (2026, 10, 4) },
			new() { DonorName = "Nina Patel", Amount = 125, Date = new (2026, 10, 9) },
			new() { DonorName = "Caleb Foster", Amount = 20, Date = new (2026, 10, 15) },
			new() { DonorName = "Amara Johnson", Amount = 45, Date = new (2026, 10, 22) },
			new() { DonorName = "Theo Clark", Amount = 80, Date = new (2026, 10, 29) },
			new() { DonorName = "Isabella Nguyen", Amount = 25, Date = new (2026, 11, 3) },
			new() { DonorName = "Ravi Shah", Amount = 50, Date = new (2026, 11, 8) },
			new() { DonorName = "Maya Thompson", Amount = 15, Date = new (2026, 11, 13) },
			new() { DonorName = "Ethan Rivera", Amount = 200, Date = new (2026, 11, 18) },
			new() { DonorName = "Zoe Parker", Amount = 30, Date = new (2026, 11, 24) },
			new() { DonorName = "Noah Davis", Amount = 65, Date = new (2026, 12, 2) },
			new() { DonorName = "Leila Hassan", Amount = 40, Date = new (2026, 12, 5) },
			new() { DonorName = "Julian Moore", Amount = 100, Date = new (2026, 12, 8) },
		};

		db.Donations.AddRange(donations);
		db.SaveChanges();

		// Generate sample contribution data randomly
		var devs = db.Developers.ToList();
		foreach (var project in db.Projects.ToList())
		{
			var random = new Random();
			for (int i = 0; i < random.Next(2, 5); i++)
			{
				var dev = devs[random.Next(devs.Count)];
				for (int j = 0; j < random.Next(1, 5); j++)
				{
					var date = new DateTime(2026, random.Next(8,12), random.Next(1,28));

					db.Contributions.Add(new() { ProjectId = project.Id, DeveloperId = dev.Id, Date = date });
				}
			}
		}
		db.SaveChanges();


		// Generate sample financial allocation data randomly
		foreach (var project in db.Projects.ToList())
		{
			var random = new Random();
			for (int i = 0; i < random.Next(0, 6); i++)
			{
				var date = new DateTime(2026, random.Next(9,12), random.Next(1,28));
				var amount = (new float[] { 30, 50, 75, 100 })[random.Next(4)];
				db.FinancialAllocations.Add(new() { ProjectId = project.Id, Date = date, Amount = amount });
			}
		}
		db.SaveChanges();


	}

	public static void DisplayDataToConsole()
	{
		using var db = new AppDbContext();
		Console.WriteLine("Listing Projects: ");
		foreach (var project in db.Projects.ToList())
		{
			Console.WriteLine("\nProject: " + project.ProjectName);
			Console.WriteLine("Description: " + project.Description);
			Console.WriteLine("Status: " + project.Status.ToString());
			var devs = db.Developers.ToList();
			foreach (var con in db.Contributions.ToList().Where(c => c.ProjectId == project.Id))
			{
				var dev = devs.Find(d => d.Id == con.DeveloperId)!;
				Console.WriteLine($"Contribution by: {dev.Name} on {con.Date:MM/dd/yy}");
			}
			Console.WriteLine();
			foreach (var allocation in db.FinancialAllocations.ToList().Where(a => a.ProjectId == project.Id))
			{
				Console.WriteLine($"Financial allocation of: {allocation.Amount:C} on {allocation.Date:MM/dd/yy}");
			}
		}
		Console.WriteLine("\nListing Donations: ");
		foreach (var donation in db.Donations.ToList())
		{
			Console.WriteLine($"Donation of {donation.Amount:C} from {donation.DonorName} on {donation.Date:MM/dd/yy} ");
		}

	}
}