namespace PanBilecik.Features.Orders;

public record Zamowienie(
    Guid Id,
    Guid UzytkownikId,
    Guid WydarzenieId,
    int LiczbaBiletow,
    DateTime DataZamowienia,
    string Status
);

public static class StatusyZamowienia
{
    public const string Nowe = "nowe";
    public const string Oplacone = "oplacone";
    public const string Anulowane = "anulowane";
}
