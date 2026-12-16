namespace PanBilecik.Features.Events;

public static class EventSeed
{
    public static EventEntry[] Examples() =>
    [
        new(Guid.Parse("11111111-0000-0000-0000-000000000001"), "Koncert jazzowy", "Filharmonia, ul. Prosta 1", new DateTime(2027, 3, 15, 19, 0, 0), 80m, 120, "Wieczór z big bandem."),
        new(Guid.Parse("11111111-0000-0000-0000-000000000002"), "Spektakl \"Dziady\"", "Teatr Wielki, pl. Teatralny 2", new DateTime(2027, 4, 2, 18, 30, 0), 45m, 0, "Wystawienie klasyki."),
        new(Guid.Parse("11111111-0000-0000-0000-000000000003"), "Festiwal filmowy", "Kino Helios, ul. Długa 10", new DateTime(2027, 5, 20, 10, 0, 0), 25m, 3, "Pokazy krótkometrażowe."),
        new(Guid.Parse("11111111-0000-0000-0000-000000000004"), "Wykład: Historia Krakowa", "Biblioteka Miejska, ul. Główna 5", new DateTime(2027, 6, 8, 17, 0, 0), 0m, 40, "Bezpłatne spotkanie."),
    ];
}
