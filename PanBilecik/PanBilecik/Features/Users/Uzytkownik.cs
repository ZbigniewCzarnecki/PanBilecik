namespace PanBilecik.Features.Users;

public record Uzytkownik(
    Guid Id,
    string Login,
    string HasloHash,
    string Rola,
    DateTime DataRejestracji
);

public static class Role
{
    public const string Admin = "admin";
    public const string Organizator = "organizator";
    public const string Klient = "klient";
}
