using CarTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace CarTracker.Data;

public class AppDbContext : DbContext
{
	public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
	{
	}

	public DbSet<Vehicle> Vehicles { get; set; } = null!;
	public DbSet<Expense> Expenses { get; set; } = null!;

	public DbSet<User> Users { get; set; } = null!;
}