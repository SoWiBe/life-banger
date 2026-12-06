using LifeBangerApi.Entities;

using Microsoft.EntityFrameworkCore;

namespace LifeBangerApi.Database;

/// <summary>
/// Context for working with Postgres
/// </summary>
public class AppDbContext : DbContext
{
    public DbSet<Topic> Topics { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
}