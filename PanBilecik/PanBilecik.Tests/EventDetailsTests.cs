using PanBilecik.Features.Events;

namespace PanBilecik.Tests;

public class EventDetailsTests
{
    private static EventEntry NewEvent(int tickets) =>
        new(Guid.NewGuid(), "Koncert", "Filharmonia, ul. Prosta 1", DateTime.Now.AddDays(7), 50m, tickets, "Opis");

    [Fact]
    public void EventWithoutTickets_IsSoldOut()
    {
        Assert.True(NewEvent(0).IsSoldOut);
    }

    [Fact]
    public void EventWithTickets_IsNotSoldOut()
    {
        Assert.False(NewEvent(5).IsSoldOut);
    }

    [Fact]
    public void GetById_ReturnsAddedEvent_OrNullForUnknownId()
    {
        var store = new EventStore();
        var ev = NewEvent(5);
        store.Add(ev);

        Assert.Equal(ev, store.GetById(ev.Id));
        Assert.Null(store.GetById(Guid.NewGuid()));
    }
}
