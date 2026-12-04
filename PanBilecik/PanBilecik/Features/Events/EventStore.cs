namespace PanBilecik.Features.Events;

public record EventEntry(
    Guid Id,
    string Name,
    string Place,
    DateTime Date,
    decimal Price,
    int TicketCount,
    string Description
);

public class EventStore
{
    private readonly List<EventEntry> _events = new();
    private readonly object _lock = new();

    public void Add(EventEntry entry)
    {
        lock (_lock)
        {
            _events.Add(entry);
        }
    }

    public IReadOnlyList<EventEntry> GetAll()
    {
        lock (_lock)
        {
            return _events.ToArray();
        }
    }
}
