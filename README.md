# PanBilecik

Platforma z biletami na wydarzenia kulturalne.
Projekt realizowany przez zespół NoName5.

## Technologie

- C#
- .NET 10
- ASP.NET Core Blazor
- Bootstrap
- xUnit

## Uruchomienie aplikacji

Do uruchomienia projektu wymagany jest .NET 10 SDK.

### 1. Pobranie repozytorium

```bash
git clone https://github.com/ZbigniewCzarnecki/PanBilecik.git
cd PanBilecik
```

### 2. Uruchomienie projektu

```bash
dotnet run --project PanBilecik/PanBilecik
```

Aplikacja jest dostępna pod adresem http://localhost:5204.

Projekt można również uruchomić w Visual Studio, otwierając plik
`PanBilecik/PanBilecik.slnx` i ustawiając PanBilecik jako projekt startowy.

## Funkcjonalności

### H1 - Lista nadchodzących wydarzeń

Lista wydarzeń dostępna jest na stronie głównej oraz pod adresem `/events`.

- Wyświetlanie nazwy wydarzenia, daty, godziny, miejsca i ceny.
- Sortowanie wydarzeń od najbliższego terminu.
- Ukrywanie wydarzeń, które już się odbyły.
- Przejście do szczegółów po kliknięciu nazwy wydarzenia.

### H2 - Szczegóły wydarzenia

Strona szczegółów dostępna jest pod adresem `/events/{id}`.

Użytkownik może sprawdzić opis wydarzenia, adres, datę, godzinę,
cenę oraz liczbę dostępnych biletów.

W przypadku braku wolnych biletów wyświetlany jest komunikat
„Wyprzedane”, a przycisk „Kup” zostaje zablokowany.

### H3 - Organizator dodaje wydarzenie

Formularz dodawania wydarzenia znajduje się pod adresem `/events/add`
oraz w menu nawigacyjnym aplikacji.

Formularz sprawdza wymagane pola, datę, cenę i liczbę biletów.
Nie można dodać wydarzenia z datą w przeszłości, ujemną ceną
lub liczbą biletów mniejszą niż 1.

Wydarzenia są przechowywane w pamięci aplikacji.
Po ponownym uruchomieniu aplikacji dodane wydarzenia zostają usunięte.

Dostęp do zapisanych wydarzeń zapewnia `EventStore.GetAll()`,
a do pojedynczego wydarzenia `EventStore.GetById()`.

### Uwierzytelnianie i ochrona tras (#38)

- Uwierzytelnianie użytkowników za pomocą Cookie Authentication.
- Zachowanie stanu zalogowania pomiędzy żądaniami HTTP.
- Automatyczne przekierowanie niezalogowanego użytkownika
  do formularza logowania dla chronionych tras.
- Powrót na pierwotną stronę po poprawnym zalogowaniu.
- Weryfikacja adresu przekierowania w celu ochrony przed Open Redirect.
- Możliwość zabezpieczania komponentów za pomocą atrybutu `[Authorize]`.

Uruchomienie aplikacji z obsługą uwierzytelniania wymaga HTTPS:

    dotnet dev-certs https --trust
    dotnet run --project PanBilecik/PanBilecik --launch-profile https

Mechanizm został zweryfikowany na tymczasowej stronie testowej.
Zabezpieczenie docelowych stron zamówień i historii zamówień
pozostaje do wykonania po ich udostępnieniu.

## Testy jednostkowe

Testy znajdują się w projekcie `PanBilecik.Tests`.

Aby je uruchomić, należy wykonać poniższą komendę
w głównym katalogu repozytorium.

```bash
dotnet test PanBilecik/PanBilecik.Tests
```

## Jak pracujemy z Gitem

Główną gałęzią projektu jest `master`.
Każde zadanie realizujemy na osobnej gałęzi.
Zmiany trafiają do gałęzi głównej poprzez Pull Request.

### 1. Rozpoczęcie pracy

Przed rozpoczęciem nowego zadania pobieramy aktualną wersję projektu.

```bash
git switch master
git pull
```

Następnie tworzymy nową gałąź dla swojego zadania.

```bash
git switch -c h2-szczegoly-wydarzenia
```

### 2. Nazewnictwo gałęzi

Nazwy gałęzi zapisujemy małymi literami, bez spacji
i polskich znaków. Poszczególne słowa oddzielamy myślnikami.

Dla historyjek użytkownika stosujemy schemat `h<numer>-krotki-opis-branch_zrodlowy`.

Przykłady:

- `h1-lista-wydarzen_master`
- `h2-szczegoly-wydarzenia_master`
- `h3-dodawanie-wydarzenia_master`

Dla pozostałych zadań stosujemy krótkie nazwy opisujące zakres pracy.

- `zasady-git`
- `testy-i-linter`
- `dane-przykladowe`

### 3. Opisy commitów

Commity powinny być krótkie i jasno opisywać wprowadzone zmiany.
Każdy commit powinien dotyczyć jednej logicznej zmiany.

W przypadku historyjek użytkownika opis rozpoczynamy od numeru historyjki.

Przykłady:

```bash
git commit -m "H1: sortowanie wydarzeń po dacie"
git commit -m "H2: dodanie widoku szczegółów wydarzenia"
git commit -m "H3: walidacja formularza dodawania wydarzenia"
```

W przypadku pozostałych zmian możemy stosować prefiksy:

- `feat:` - nowa funkcjonalność
- `fix:` - poprawa błędu
- `docs:` - zmiany w dokumentacji
- `test:` - dodanie lub poprawa testów
- `ui:` - zmiany w wyglądzie aplikacji

Przykłady:

```bash
git commit -m "docs: dodanie zasad pracy z Gitem"
git commit -m "fix: poprawa walidacji ceny biletu"
git commit -m "ui: odświeżenie wyglądu strony głównej"
```

### 4. Wysyłanie zmian

Przed wykonaniem commita sprawdzamy zmienione pliki.

```bash
git status
git diff
```

Dodajemy wybrane pliki i zapisujemy zmiany.

```bash
git add README.md
git commit -m "docs: dodanie zasad pracy z Gitem"
```

Przy pierwszym wysłaniu nowej gałęzi używamy komendy:

```bash
git push -u origin zasady-git
```

Przy kolejnych zmianach na tej samej gałęzi wystarczy:

```bash
git push
```

### 5. Pull Request i przegląd kodu

Po zakończeniu zadania tworzymy Pull Request na GitHubie.

1. Wybieramy swoją gałąź oraz `master` jako gałąź docelową.
2. Wpisujemy tytuł opisujący wykonane zadanie.
3. W opisie przedstawiamy zakres zmian i sposób ich sprawdzenia.
4. Powiązujemy Pull Request z odpowiednim issue.
5. Wybieramy osobę odpowiedzialną za przegląd kodu.
6. Przenosimy zadanie na tablicy do kolumny „Przegląd”.

Autor nie zatwierdza własnego Pull Requesta.
Recenzent sprawdza zmiany, zgłasza ewentualne poprawki
i po zatwierdzeniu scala gałąź z `master`.

Po scaleniu można usunąć gałąź zadania.

### 6. Rozwiązywanie konfliktów

Jeżeli podczas pracy inna osoba wprowadziła zmiany w tych samych
fragmentach pliku, może wystąpić konflikt.

Na swojej gałęzi pobieramy aktualne zmiany z repozytorium.

```bash
git fetch origin
git merge origin/master
```

Następnie:

1. Otwieramy pliki, w których wystąpił konflikt.
2. Ustalamy z drugą osobą, które zmiany należy zachować.
3. Poprawiamy zawartość plików i usuwamy znaczniki konfliktu.
4. Sprawdzamy poprawność działania projektu.
5. Zapisujemy i wysyłamy rozwiązanie konfliktu.

Przykład dla konfliktu w README:

```bash
git add README.md
git commit -m "Rozwiązanie konfliktu w README"
git push
```

### 7. Zakończenie zadania

Zadanie uznajemy za zakończone, gdy:

- Spełnia kryteria akceptacji określone w issue.
- Aplikacja działa poprawnie.
- Testy jednostkowe przechodzą.
- Dokumentacja została uzupełniona.
- Zmiany zostały sprawdzone i zatwierdzone przez inną osobę.
- Pull Request został scalony z gałęzią `master`.
- Product Owner zaakceptował wykonane zadanie.

Po spełnieniu powyższych warunków przenosimy zadanie
do kolumny „Zrobione” na tablicy projektu.

## Dokumentacja zespołu

- [Karta zespołu](karta-zespolu.md)
- [Karta sprintu](karta-sprintu.md)
- [Członkowie zespołu](czlonkowie-zespolu.md)
