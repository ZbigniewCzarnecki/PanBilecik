using Microsoft.EntityFrameworkCore;
using PanBilecik.Features.Orders;
using PanBilecik.Features.Users;

namespace PanBilecik.Features.Events;

public class EventDbContext(DbContextOptions<EventDbContext> options) : DbContext(options)
{
    public DbSet<EventEntry> Events => Set<EventEntry>();
    public DbSet<Uzytkownik> Uzytkownicy => Set<Uzytkownik>();
    public DbSet<Zamowienie> Zamowienia => Set<Zamowienie>();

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

        modelBuilder.Entity<Uzytkownik>(u =>
        {
            u.ToTable("Uzytkownicy");
            u.HasKey(x => x.Id);
            u.Property(x => x.Login).HasColumnName("Login").HasMaxLength(50).IsRequired();
            u.HasIndex(x => x.Login).IsUnique();
            u.Property(x => x.HasloHash).HasColumnName("HasloHash").HasMaxLength(255).IsRequired();
            u.Property(x => x.Rola).HasColumnName("Rola").HasMaxLength(20).IsRequired();
            u.ToTable(t => t.HasCheckConstraint("CK_Uzytkownicy_Rola", "`Rola` IN ('admin', 'organizator', 'klient')"));
            u.Property(x => x.DataRejestracji).HasColumnName("DataRejestracji");
        });

        modelBuilder.Entity<Zamowienie>(z =>
        {
            z.ToTable("Zamowienia");
            z.HasKey(x => x.Id);
            z.Property(x => x.UzytkownikId).HasColumnName("UzytkownikId");
            z.Property(x => x.WydarzenieId).HasColumnName("WydarzenieId");
            z.Property(x => x.LiczbaBiletow).HasColumnName("LiczbaBiletow");
            z.Property(x => x.DataZamowienia).HasColumnName("DataZamowienia");
            z.Property(x => x.Status).HasColumnName("Status").HasMaxLength(20).IsRequired();
            z.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Zamowienia_LiczbaBiletow", "`LiczbaBiletow` > 0");
                t.HasCheckConstraint("CK_Zamowienia_Status", "`Status` IN ('nowe', 'oplacone', 'anulowane')");
            });
            z.HasOne<Uzytkownik>()
                .WithMany()
                .HasForeignKey(x => x.UzytkownikId)
                .OnDelete(DeleteBehavior.Restrict);
            z.HasOne<EventEntry>()
                .WithMany()
                .HasForeignKey(x => x.WydarzenieId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
