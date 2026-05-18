namespace MCPServer.Tasks.Persistence.Entities;

public sealed class Scheduler
{
    public Guid Id { get; set; }
    public DateTime Scheduled { get; set; }
    public bool Repeating { get; set; }
    public List<Message> Messages { get; set; } = [];
}