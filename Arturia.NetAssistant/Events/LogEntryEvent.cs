using Arturia.NetAssistant.Models;
using Prism.Events;

namespace Arturia.NetAssistant.Events;

public sealed class LogEntryEvent : PubSubEvent<LogEntry>
{
}
