using MCPServer.Tasks.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace MCPServer.Tasks.Persistence;

public sealed class ApplicationContext(DbContextOptions<ApplicationContext> options) : DbContext(options)
{
    public DbSet<Scheduler> Schedulers { get; set; }
    public DbSet<Message> Messages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Scheduler>().HasMany(x => x.Messages);

        base.OnModelCreating(modelBuilder);
    }
}