# PanBilecik

Platforma z biletami na wydarzenia kulturalne.
Projekt realizowany przez zespĂłĹ‚ NoName5.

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

Aplikacja jest dostÄ™pna pod adresem http://localhost:5204.

Projekt moĹĽna rĂłwnieĹĽ uruchomiÄ‡ w Visual Studio, otwierajÄ…c plik
`PanBilecik/PanBilecik.slnx` i ustawiajÄ…c PanBilecik jako projekt startowy.

## FunkcjonalnoĹ›ci

### H1 - Lista nadchodzÄ…cych wydarzeĹ„

Lista wydarzeĹ„ dostÄ™pna jest na stronie gĹ‚Ăłwnej oraz pod adresem `/events`.

- WyĹ›wietlanie nazwy wydarzenia, daty, godziny, miejsca i ceny.
- Sortowanie wydarzeĹ„ od najbliĹĽszego terminu.
- Ukrywanie wydarzeĹ„, ktĂłre juĹĽ siÄ™ odbyĹ‚y.
- PrzejĹ›cie do szczegĂłĹ‚Ăłw po klikniÄ™ciu nazwy wydarzenia.

### H2 - SzczegĂłĹ‚y wydarzenia

Strona szczegĂłĹ‚Ăłw dostÄ™pna jest pod adresem `/events/{id}`.

UĹĽytkownik moĹĽe sprawdziÄ‡ opis wydarzenia, adres, datÄ™, godzinÄ™,
cenÄ™ oraz liczbÄ™ dostÄ™pnych biletĂłw.

W przypadku braku wolnych biletĂłw wyĹ›wietlany jest komunikat
â€žWyprzedaneâ€ť, a przycisk â€žKupâ€ť zostaje zablokowany.

### H3 - Organizator dodaje wydarzenie

Formularz dodawania wydarzenia znajduje siÄ™ pod adresem `/events/add`
oraz w menu nawigacyjnym aplikacji.

Formularz sprawdza wymagane pola, datÄ™, cenÄ™ i liczbÄ™ biletĂłw.
Nie moĹĽna dodaÄ‡ wydarzenia z datÄ… w przeszĹ‚oĹ›ci, ujemnÄ… cenÄ…
lub liczbÄ… biletĂłw mniejszÄ… niĹĽ 1.

Wydarzenia sÄ… przechowywane w pamiÄ™ci aplikacji.
Po ponownym uruchomieniu aplikacji dodane wydarzenia zostajÄ… usuniÄ™te.

DostÄ™p do zapisanych wydarzeĹ„ zapewnia `EventStore.GetAll()`,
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

Testy znajdujÄ… siÄ™ w projekcie `PanBilecik.Tests`.

Aby je uruchomiÄ‡, naleĹĽy wykonaÄ‡ poniĹĽszÄ… komendÄ™
w gĹ‚Ăłwnym katalogu repozytorium.

```bash
dotnet test PanBilecik/PanBilecik.Tests
```

## Jak pracujemy z Gitem

GĹ‚ĂłwnÄ… gaĹ‚Ä™ziÄ… projektu jest `master`.
KaĹĽde zadanie realizujemy na osobnej gaĹ‚Ä™zi.
Zmiany trafiajÄ… do gaĹ‚Ä™zi gĹ‚Ăłwnej poprzez Pull Request.

### 1. RozpoczÄ™cie pracy

Przed rozpoczÄ™ciem nowego zadania pobieramy aktualnÄ… wersjÄ™ projektu.

```bash
git switch master
git pull
```

NastÄ™pnie tworzymy nowÄ… gaĹ‚Ä…Ĺş dla swojego zadania.

```bash
git switch -c h2-szczegoly-wydarzenia
```

### 2. Nazewnictwo gaĹ‚Ä™zi

Nazwy gaĹ‚Ä™zi zapisujemy maĹ‚ymi literami, bez spacji
i polskich znakĂłw. PoszczegĂłlne sĹ‚owa oddzielamy myĹ›lnikami.

Dla historyjek uĹĽytkownika stosujemy schemat `h<numer>-krotki-opis-branch_zrodlowy`.

PrzykĹ‚ady:

- `h1-lista-wydarzen_master`
- `h2-szczegoly-wydarzenia_master`
- `h3-dodawanie-wydarzenia_master`

Dla pozostaĹ‚ych zadaĹ„ stosujemy krĂłtkie nazwy opisujÄ…ce zakres pracy.

- `zasady-git`
- `testy-i-linter`
- `dane-przykladowe`

### 3. Opisy commitĂłw

Commity powinny byÄ‡ krĂłtkie i jasno opisywaÄ‡ wprowadzone zmiany.
KaĹĽdy commit powinien dotyczyÄ‡ jednej logicznej zmiany.

W przypadku historyjek uĹĽytkownika opis rozpoczynamy od numeru historyjki.

PrzykĹ‚ady:

```bash
git commit -m "H1: sortowanie wydarzeĹ„ po dacie"
git commit -m "H2: dodanie widoku szczegĂłĹ‚Ăłw wydarzenia"
git commit -m "H3: walidacja formularza dodawania wydarzenia"
```

W przypadku pozostaĹ‚ych zmian moĹĽemy stosowaÄ‡ prefiksy:

- `feat:` - nowa funkcjonalnoĹ›Ä‡
- `fix:` - poprawa bĹ‚Ä™du
- `docs:` - zmiany w dokumentacji
- `test:` - dodanie lub poprawa testĂłw
- `ui:` - zmiany w wyglÄ…dzie aplikacji

PrzykĹ‚ady:

```bash
git commit -m "docs: dodanie zasad pracy z Gitem"
git commit -m "fix: poprawa walidacji ceny biletu"
git commit -m "ui: odĹ›wieĹĽenie wyglÄ…du strony gĹ‚Ăłwnej"
```

### 4. WysyĹ‚anie zmian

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

Przy pierwszym wysĹ‚aniu nowej gaĹ‚Ä™zi uĹĽywamy komendy:

```bash
git push -u origin zasady-git
```

Przy kolejnych zmianach na tej samej gaĹ‚Ä™zi wystarczy:

```bash
git push
```

### 5. Pull Request i przeglÄ…d kodu

Po zakoĹ„czeniu zadania tworzymy Pull Request na GitHubie.

1. Wybieramy swojÄ… gaĹ‚Ä…Ĺş oraz `master` jako gaĹ‚Ä…Ĺş docelowÄ….
2. Wpisujemy tytuĹ‚ opisujÄ…cy wykonane zadanie.
3. W opisie przedstawiamy zakres zmian i sposĂłb ich sprawdzenia.
4. PowiÄ…zujemy Pull Request z odpowiednim issue.
5. Wybieramy osobÄ™ odpowiedzialnÄ… za przeglÄ…d kodu.
6. Przenosimy zadanie na tablicy do kolumny â€žPrzeglÄ…dâ€ť.

Autor nie zatwierdza wĹ‚asnego Pull Requesta.
Recenzent sprawdza zmiany, zgĹ‚asza ewentualne poprawki
i po zatwierdzeniu scala gaĹ‚Ä…Ĺş z `master`.

Po scaleniu moĹĽna usunÄ…Ä‡ gaĹ‚Ä…Ĺş zadania.

### 6. RozwiÄ…zywanie konfliktĂłw

JeĹĽeli podczas pracy inna osoba wprowadziĹ‚a zmiany w tych samych
fragmentach pliku, moĹĽe wystÄ…piÄ‡ konflikt.

Na swojej gaĹ‚Ä™zi pobieramy aktualne zmiany z repozytorium.

```bash
git fetch origin
git merge origin/master
```

NastÄ™pnie:

1. Otwieramy pliki, w ktĂłrych wystÄ…piĹ‚ konflikt.
2. Ustalamy z drugÄ… osobÄ…, ktĂłre zmiany naleĹĽy zachowaÄ‡.
3. Poprawiamy zawartoĹ›Ä‡ plikĂłw i usuwamy znaczniki konfliktu.
4. Sprawdzamy poprawnoĹ›Ä‡ dziaĹ‚ania projektu.
5. Zapisujemy i wysyĹ‚amy rozwiÄ…zanie konfliktu.

PrzykĹ‚ad dla konfliktu w README:

```bash
git add README.md
git commit -m "RozwiÄ…zanie konfliktu w README"
git push
```

### 7. ZakoĹ„czenie zadania

Zadanie uznajemy za zakoĹ„czone, gdy:

- SpeĹ‚nia kryteria akceptacji okreĹ›lone w issue.
- Aplikacja dziaĹ‚a poprawnie.
- Testy jednostkowe przechodzÄ….
- Dokumentacja zostaĹ‚a uzupeĹ‚niona.
- Zmiany zostaĹ‚y sprawdzone i zatwierdzone przez innÄ… osobÄ™.
- Pull Request zostaĹ‚ scalony z gaĹ‚Ä™ziÄ… `master`.
- Product Owner zaakceptowaĹ‚ wykonane zadanie.

Po speĹ‚nieniu powyĹĽszych warunkĂłw przenosimy zadanie
do kolumny â€žZrobioneâ€ť na tablicy projektu.

## Dokumentacja zespoĹ‚u

- [Karta zespoĹ‚u](karta-zespolu.md)
- [Karta sprintu](karta-sprintu.md)
- [CzĹ‚onkowie zespoĹ‚u](czlonkowie-zespolu.md)
