using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace SoftwareProjectManagementApp.Models;
public class AppDbContext : DbContext
{
	// Users table
    public DbSet<User> Users => Set<User>();

	// Projects and developers
    public DbSet<Project> Projects => Set<Project>();
	public DbSet<Contribution> Contributions => Set<Contribution>();
	public DbSet<Developer> Developers => Set<Developer>();

	// Donations and finances 
	public DbSet<Donation> Donations => Set<Donation>();
	public DbSet<FinancialAllocation> FinancialAllocations => Set<FinancialAllocation>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<Project>().Property(p => p.Status).
			HasConversion<string>().HasMaxLength(20);
	}
    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=data/database.db");
}

// Object that represents represent a software project
public class Project
{
	public enum ProjectStatus { Ongoing, Cancelled, Finished, Paused }
	public int Id { get; set; }
	[MaxLength(50)] public required string ProjectName { get; set; }
	[MaxLength(300)] public required string Description { get; set; }
	public ProjectStatus Status { get; set; }
	public ICollection<Contribution> Contributions { get; set; } = [];
}

// Object that represents an individual project contribution
public class Contribution
{
	public int Id { get; set; }
	public DateTime Date { get; set; }

	public int ProjectId { get; set; }
	public int DeveloperId { get; set; }
}

// Object that represents a developer
public class Developer
{
	public int Id { get; set; }
	[MaxLength(50)] public required string Name { get; set; }
	[MaxLength(100)] public required string Email { get; set; }
}

// Object that represents a donation
public class Donation
{
	public int Id { get; set; }
	public DateTime Date { get; set; }
	public float Amount { get; set; }
	public required string DonorName { get; set; }
}

// Object that represents a financial allocation to a project
public class FinancialAllocation
{
	public int Id { get; set; }
	public int ProjectId { get; set; }
	public float Amount { get; set; }
	public DateTime Date { get; set; }
}