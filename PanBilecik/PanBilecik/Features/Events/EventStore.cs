namespace PanBilecik.Features.Events;

public record EventEntry(
    Guid Id,
    string Name,
    string Place,
    DateTime Date,
    decimal Price,
    int TicketCount,
    string Description
)
{
    // Na razie TicketCount to liczba wolnych biletów; zakup (H4) będzie ją zmniejszał.
    public bool IsSoldOut => TicketCount <= 0;
}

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

    public EventEntry? GetById(Guid id)
    {
        lock (_lock)
        {
            return _events.FirstOrDefault(e => e.Id == id);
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
