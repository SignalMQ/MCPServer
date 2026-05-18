using MCPServer.Tasks.Persistence;
using MCPServer.Tasks.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace MCPServer.Tasks.Services;

public sealed class SchedulerService : IDisposable
{
    readonly System.Timers.Timer _timer;
    readonly ApplicationContext _context;

    public event Action<ICollection<Scheduler>>? SchedulerRaised;

    public SchedulerService(ApplicationContext context)
    {
        _timer = new(TimeSpan.FromSeconds(1));
        _context = context;

        _timer.Elapsed += Elapsed;
        _timer.Start();
    }

    private async void Elapsed(object? sender, System.Timers.ElapsedEventArgs e)
    {
        var schedulers = await _context.Schedulers
            .AsNoTracking()
            .Include(s => s.Messages)
            .Where(s => s.Scheduled == e.SignalTime)
            .ToListAsync();

        if (schedulers.Count > 0)
            SchedulerRaised?.Invoke(schedulers);
    }

    public async Task<Guid> AddSchedulerAsync(Scheduler scheduler)
    {
        await _context.Schedulers.AddAsync(scheduler);
        await _context.SaveChangesAsync();
        return scheduler.Id;
    }

    public async Task<Guid> RemoveSchedulerAsync(Scheduler scheduler)
    {
        _context.Schedulers.Remove(scheduler);
        await _context.SaveChangesAsync();
        return scheduler.Id;
    }

    public async Task<Guid> UpdateSchedulerAsync(Scheduler scheduler)
    {
        _context.Schedulers.Update(scheduler);
        await _context.SaveChangesAsync();
        return scheduler.Id;
    }

    public async Task<ICollection<Scheduler>> GetSchedulersAsync()
    {
        return await _context.Schedulers
            .AsNoTracking()
            .Include(s => s.Messages)
            .ToListAsync();
    }

    public async Task<Scheduler?> GetSchedulerAsync(Guid id)
    {
        return await _context.Schedulers
            .AsNoTracking()
            .Include(s => s.Messages)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public void Dispose()
    {
        _timer.Stop();
        _timer.Dispose();
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}