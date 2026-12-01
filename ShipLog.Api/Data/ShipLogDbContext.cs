using Microsoft.EntityFrameworkCore;
using ShipLog.Api.Models;

namespace ShipLog.Api.Data;

// The EF Core "unit of work": tracks entities you load/add and writes the changes
// to SQLite when you call SaveChangesAsync(). Roughly JPA's EntityManager.
// Registered in Program.cs with a per-request (scoped) lifetime.
public class ShipLogDbContext(DbContextOptions<ShipLogDbContext> options) : DbContext(options)
{
    // Each DbSet is one table. `=> Set<T>()` is a read-only property that never returns null.
    public DbSet<Application> Applications => Set<Application>();
    public DbSet<DeployTarget> DeployTargets => Set<DeployTarget>();
    public DbSet<Deployment> Deployments => Set<Deployment>();
}
