using Microsoft.EntityFrameworkCore;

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

public class EventStore(IDbContextFactory<EventDbContext> factory)
{
    public void Add(EventEntry entry)
    {
        using var db = factory.CreateDbContext();
        db.Events.Add(entry);
        db.SaveChanges();
    }

    public EventEntry? GetById(Guid id)
    {
        using var db = factory.CreateDbContext();
        return db.Events.AsNoTracking().FirstOrDefault(e => e.Id == id);
    }

    public IReadOnlyList<EventEntry> GetAll()
    {
        using var db = factory.CreateDbContext();
        return db.Events.AsNoTracking().ToArray();
    }
}
