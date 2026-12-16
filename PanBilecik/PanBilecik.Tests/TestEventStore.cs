using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PanBilecik.Features.Events;

namespace PanBilecik.Tests;

// Tworzy EventStore na bazie SQLite w pamięci, z osobną bazą dla każdego testu.
internal static class TestEventStore
{
    public static EventStore Create()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<EventDbContext>()
            .UseSqlite(connection)
            .Options;

        using (var db = new EventDbContext(options))
        {
            db.Database.EnsureCreated();
        }

        return new EventStore(new Factory(options));
    }

    private sealed class Factory(DbContextOptions<EventDbContext> options) : IDbContextFactory<EventDbContext>
    {
        public EventDbContext CreateDbContext() => new(options);
    }
}
