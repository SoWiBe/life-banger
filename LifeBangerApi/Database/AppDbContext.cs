using LifeBangerApi.Entities;

using Microsoft.EntityFrameworkCore;

namespace LifeBangerApi.Database;

/// <summary>
/// Context for working with Postgres
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Topic> Topics { get; set; }
}