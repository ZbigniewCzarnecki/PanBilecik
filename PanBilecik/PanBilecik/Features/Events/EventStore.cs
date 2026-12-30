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

    public bool TryPurchaseTickets(Guid eventId, int requestedTickets)
    {
        lock (_lock)
        {
            var index = _events.FindIndex(e => e.Id == eventId);
            if (index < 0)
                return false;

            var current = _events[index];
            if (!TicketOrderValidator.CanPurchaseTickets(requestedTickets, current.TicketCount))
                return false;

            _events[index] = current with { TicketCount = current.TicketCount - requestedTickets };
            return true;
        }
    }
}