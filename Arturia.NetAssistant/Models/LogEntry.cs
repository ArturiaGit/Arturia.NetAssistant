namespace Arturia.NetAssistant.Models;

public sealed record LogEntry(
    DateTime Timestamp,
    string Protocol,
    string Direction,
    string Endpoint,
    string Content);
