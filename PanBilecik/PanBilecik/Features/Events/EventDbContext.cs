using Microsoft.EntityFrameworkCore;

namespace PanBilecik.Features.Events;

public class EventDbContext(DbContextOptions<EventDbContext> options) : DbContext(options)
{
    public DbSet<EventEntry> Events => Set<EventEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EventEntry>(e =>
        {
            e.ToTable("Wydarzenia");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("Id");
            e.Property(x => x.Name).HasColumnName("Nazwa").HasMaxLength(200).IsRequired();
            e.Property(x => x.Place).HasColumnName("Miejsce").HasMaxLength(300).IsRequired();
            e.Property(x => x.Date).HasColumnName("Data");
            e.Property(x => x.Price).HasColumnName("Cena").HasPrecision(10, 2);
            e.Property(x => x.TicketCount).HasColumnName("LiczbaBiletow");
            e.Property(x => x.Description).HasColumnName("Opis").HasMaxLength(2000);
            e.Ignore(x => x.IsSoldOut);
        });
    }
}
