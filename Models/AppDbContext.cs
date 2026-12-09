using Microsoft.EntityFrameworkCore;

namespace SoftwareProjectManagementApp.Models;
public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=data/database.db");
}

