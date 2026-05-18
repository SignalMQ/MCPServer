using MCPServer.Tasks.Persistence;
using MCPServer.Tasks.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MCPServer.Tasks;

public static class DependencyInjection
{
    public static IServiceCollection AddTasks(this IServiceCollection services)
    {
        return services
            .AddDbContext<ApplicationContext>(options =>
                options.UseSqlite("Data Source=app.db"), ServiceLifetime.Singleton)
            .AddSingleton<SchedulerService>();
    }
}