# Infrastruktura bazy danych

Dokument opisuje, jak uruchomić bazę MySQL dla aplikacji PanBilecik, jak działa połączenie z kodem i jak wykonać migracje.

## 1. Wymagania

| Składnik | Wersja | Uwagi |
|---|---|---|
| MySQL Server | 8.0 lub 8.4 | Bezpłatny (MySQL Community); zweryfikowane na 8.0 |
| .NET SDK | 10 | Projekt targetuje `net10.0` |
| dotnet-ef | 10.x | `dotnet tool install --global dotnet-ef --version 10.*` |

## 2. Instalacja MySQL na Windows

Najprościej przez winget:

```powershell
winget install --id Oracle.MySQL -e
```

**Uwaga:** winget instaluje same pliki serwera (`C:\Program Files\MySQL\MySQL Server 8.4\`). Nie tworzy usługi ani hasła roota, więc trzeba jeszcze wykonać konfigurację. Najprościej:

1. Pobierz **MySQL Installer for Windows** z [dev.mysql.com/downloads/installer](https://dev.mysql.com/downloads/installer/) (winget go nie instaluje) i uruchom go.
2. Wybierz **Reconfigure** przy MySQL Server 8.4 i przejdź kreator z ustawieniami:
   - typ: **Development Computer**,
   - port: **3306** (domyślny),
   - ustaw hasło dla użytkownika `root` i zapisz je w bezpiecznym miejscu,
   - uruchom MySQL jako usługę Windows (nazwa usługi np. `MySQL84`).

Kreator wymaga uprawnień administratora.

Sprawdzenie, czy usługa działa:

```powershell
Get-Service MySQL*
```

## 3. Utworzenie bazy i użytkownika

Skrypt: [`docs/db/01_create_database.sql`](db/01_create_database.sql).

```bash
mysql -u root -p < docs/db/01_create_database.sql
```

Skrypt tworzy:
- bazę `panbilecik` (kodowanie `utf8mb4`, obsługa polskich znaków),
- użytkownika `pan_app` z prawami do bazy `panbilecik`.

Przed uruchomieniem zmień hasło `ZMIEN_MNIE` w skrypcie.

## 4. Konfiguracja połączenia

Connection string jest w `PanBilecik/appsettings.json`, w sekcji `ConnectionStrings:Default`:

```
Server=localhost;Port=3306;Database=panbilecik;User ID=pan_app;Password=ZMIEN_MNIE;
```

**Nie wpisuj prawdziwego hasła do pliku w repozytorium.** Na maszynie dewelopera hasło podajemy jedną z metod:

- zmienna środowiskowa (PowerShell, na bieżącą sesję):
  ```powershell
  $env:ConnectionStrings__Default = "Server=localhost;Port=3306;Database=panbilecik;User ID=pan_app;Password=TWOJE_HASLO;"
  ```
- user secrets (w katalogu projektu `PanBilecik`):
  ```powershell
  dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost;Port=3306;Database=panbilecik;User ID=pan_app;Password=TWOJE_HASLO;"
  ```

## 5. Migracje EF Core

Migracje są w `PanBilecik/Migrations/`. Przy starcie aplikacja wywołuje `Database.Migrate()`, czyli stosuje brakujące migracje automatycznie.

Ręczne zastosowanie (z katalogu `PanBilecik/PanBilecik`):

```powershell
dotnet ef database update --context EventDbContext
```

Dodanie nowej migracji po zmianie modelu:

```powershell
dotnet ef migrations add NazwaMigracji --context EventDbContext --output-dir Migrations
```

Migracja `InitialCreate` tworzy tabelę `Wydarzenia`:

| Kolumna | Typ MySQL | Opis |
|---|---|---|
| `Id` | `char(36)` | klucz główny (GUID) |
| `Nazwa` | `varchar(200)` | nazwa wydarzenia, wymagana |
| `Miejsce` | `varchar(300)` | miejsce, wymagane |
| `Data` | `datetime(6)` | data i godzina wydarzenia |
| `Cena` | `decimal(10,2)` | cena biletu |
| `LiczbaBiletow` | `int` | liczba wolnych biletów |
| `Opis` | `varchar(2000)` | opis wydarzenia |

Nazwy w bazie są po polsku. W kodzie C# właściwości zostają po angielsku, a mapowanie jest w `Features/Events/EventDbContext.cs`.

## 6. Uruchomienie aplikacji

```powershell
cd PanBilecik\PanBilecik
dotnet run
```

Przy pierwszym starcie aplikacja:
1. łączy się z bazą `panbilecik`,
2. tworzy tabelę `Wydarzenia` (migracja),
3. dodaje 4 przykładowe wydarzenia, jeśli tabela jest pusta.

## 7. Testy

Testy jednostkowe (`PanBilecik.Tests`) **nie wymagają MySQL**. Używają SQLite w pamięci przez `TestEventStore`:

```powershell
dotnet test PanBilecik.Tests
```

## 8. Kopia zapasowa i odtworzenie

Kopia (z datą w nazwie pliku):

```powershell
$data = Get-Date -Format "yyyyMMdd_HHmmss"
mysqldump -u pan_app -p panbilecik > "backup_panbilecik_$data.sql"
```

Odtworzenie:

```powershell
mysql -u root -p panbilecik < backup_panbilecik_YYYYMMDD_HHMMSS.sql
```

Pełny skrypt z obsługą błędów zostanie dodany w ramach projektu z przedmiotu.

## 9. Rozwiązywanie problemów

| Objaw | Przyczyna i rozwiązanie |
|---|---|
| `Unable to connect to any of the specified MySQL hosts` | Usługa MySQL nie działa. Sprawdź `Get-Service MySQL*` i uruchom ją (u nas: `MySQL80`). |
| `Access denied for user 'pan_app'` | Złe hasło albo brak skryptu `01_create_database.sql`. |
| `Unknown database 'panbilecik'` | Nie uruchomiono skryptu tworzącego bazę. |
| Polskie znaki w bazie wyglądają źle | Sprawdź, czy baza ma `utf8mb4` (`SHOW CREATE DATABASE panbilecik;`). |
