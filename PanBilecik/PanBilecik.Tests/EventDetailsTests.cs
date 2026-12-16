using PanBilecik.Features.Events;

namespace PanBilecik.Tests;

public class EventDetailsTests
{
    private static EventEntry NewEvent(int tickets) =>
        new(Guid.NewGuid(), "Koncert", "Filharmonia, ul. Prosta 1", DateTime.Now.AddDays(7), 50m, tickets, "Opis");

    private static EventEntry[] ExampleEvents() =>
    [
        new(Guid.NewGuid(), "Koncert jazzowy", "Filharmonia, ul. Prosta 1", new DateTime(2027, 3, 15, 19, 0, 0), 80m, 120, "Wieczór z big bandem."),
        new(Guid.NewGuid(), "Spektakl \"Dziady\"", "Teatr Wielki, pl. Teatralny 2", new DateTime(2027, 4, 2, 18, 30, 0), 45m, 0, "Wystawienie klasyki."),
        new(Guid.NewGuid(), "Festiwal filmowy", "Kino Helios, ul. Długa 10", new DateTime(2027, 5, 20, 10, 0, 0), 25m, 3, "Pokazy krótkometrażowe."),
        new(Guid.NewGuid(), "Wykład: Historia Krakowa", "Biblioteka Miejska, ul. Główna 5", new DateTime(2027, 6, 8, 17, 0, 0), 0m, 40, "Bezpłatne spotkanie."),
    ];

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

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void EventWithNoOrNegativeTickets_IsSoldOut(int tickets)
    {
        Assert.True(NewEvent(tickets).IsSoldOut);
    }

    [Fact]
    public void ExampleEvents_SoldOutFlagMatchesTicketCount()
    {
        var soldOut = ExampleEvents().Where(e => e.IsSoldOut).Select(e => e.Name).ToArray();

        Assert.Equal(new[] { "Spektakl \"Dziady\"" }, soldOut);
    }

    [Fact]
    public void GetById_ReturnsAddedEvent_OrNullForUnknownId()
    {
        var store = TestEventStore.Create();
        var ev = NewEvent(5);
        store.Add(ev);

        Assert.Equal(ev, store.GetById(ev.Id));
        Assert.Null(store.GetById(Guid.NewGuid()));
    }

    [Fact]
    public void GetById_FindsEachExampleEvent()
    {
        var store = TestEventStore.Create();
        var events = ExampleEvents();
        foreach (var ev in events)
        {
            store.Add(ev);
        }

        foreach (var ev in events)
        {
            Assert.Equal(ev, store.GetById(ev.Id));
        }
    }

    [Fact]
    public void GetAll_ReturnsExampleEventsInInsertionOrder()
    {
        var store = TestEventStore.Create();
        var events = ExampleEvents();
        foreach (var ev in events)
        {
            store.Add(ev);
        }

        Assert.Equal(events, store.GetAll());
    }

    [Fact]
    public void GetAll_EmptyStore_ReturnsNoEvents()
    {
        var store = TestEventStore.Create();

        Assert.Empty(store.GetAll());
    }
}
