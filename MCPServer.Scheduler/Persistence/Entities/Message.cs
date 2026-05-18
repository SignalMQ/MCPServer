namespace MCPServer.Tasks.Persistence.Entities;

public sealed class Message
{
    public Guid Id { get; set; }
    public Guid SchedulerId { get; set; }
    public required string Content { get; set; }
}