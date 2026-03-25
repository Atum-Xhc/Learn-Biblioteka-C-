Implementacja oprogramowania zgodnie z diagramami UML, w tym asocjacji, agregacji i generalizacji


1. Opis środowiska pracy
Komputer: MacBook Air (nr lub nazwa wg uczelni/laboratorium)
System operacyjny: macOS (np. 14.xxx lub inny)
IDE / edytor: Visual Studio Code + rozszerzenie C# (omnisharp)
Platforma .NET: .NET SDK 10.0.103
Język programowania: C# (konsolowa aplikacja)
Narzędzia pomocnicze: terminal z dotnet (dotnet new/restore/build/run), Git


2. Wstęp
Celem laboratorium było zaprojektowanie i implementacja prostego modelu biblioteki w C#, z użyciem klas i dziedziczenia zgodnie z diagramem UML. Temat jest ważny, ponieważ uczy praktycznego odwzorowania relacji obiektowych (asocjacja, agregacja, generalizacja) do kodu i utrwalenia zasad OOP.


3. Cel i zakres pracy
Cele:
Utworzyć klasę abstrakcyjną Ksiazka.
Zaimplementować klasy pochodne (generalizacja): Powiesc, Czasopismo, PodrecznikAkademicki.
Pokazać relacje: asocjacja między obiektami (tworzenie instancji, wywołanie metod) i agregacja (możliwość utworzenia kolekcji obiektów, np. lista książek).
Zbudować działający program konsolowy wypisujący dane.
Zakres:
Projekt UML -> implementacja .
Testy manualne przez uruchomienie aplikacji (dotnet run).
Omówienie wyników w raporcie.


4. Metodologia
Kroki wykonane podczas laboratorium:
Analiza wymagań i szkic diagramu klas UML.
Utworzenie projektu .NET: dotnet new console -n LabKsiazki.
Implementacja klasy Ksiazka jako klasy abstrakcyjnej (właściwości + WypiszInformacje()).
Implementacja podklas Powiesc, Czasopismo, PodrecznikAkademicki (dziedziczenie).
Wygenerowanie przykładowych obiektów w Main() i wywołania metody.
Uruchomienie: dotnet run, weryfikacja konsoli.
Dokumentacja wyników.

Techniki:
Dziedziczenie (generalizacja).
Polimorficzne override metody.
Prosta asocjacja: program posiada referencje do obiektów książek.
Potencjalna agregacja: można rozszerzyć do List<Ksiazka>.


5. Opis zadań (szczegóły i kod)
Zadanie 1: Klasa bazowa Ksiazka
definicja właściwości: Tytul, Autor, RokWydania, Cena, IloscStron.
metoda abstrakcyjna WypiszInformacje().
Zadanie 2: Klasy pochodne (generalizacja)
Powiesc: dodatkowe Gatunek, JestCzesciaSerii,
Czasopismo: Tematyka, NumerWydania, JestToWydanieSpecjalne,
PodrecznikAkademicki: Dziedzina, PoziomTrudnosci, ZawieraMaterialyOnline.
Zadanie 3: Wypisywanie w Main()
Kod (fragment kluczowy):

Zadanie 4: Relacje UML w kodzie
generalizacja: Powiesc : Ksiazka, itd.
asocjacja: Program.Main tworzy powiązanie do instancji.
agregacja (rozszerzenie): np.


6. Analiza wyników
Wyniki:

Aplikacja poprawnie kompiluje się i wypisuje dane.
Metoda WypiszInformacje() dla każdej klasy działa zgodnie z polimorfizmem.
Brak błędów w tworzeniu dziedziczenia.
Trudności:

Pierwotnie brak projektu .csproj w katalogu głównym (surowy pojedynczy plik Lab-Ksiazki.cs), dlatego najpierw trzeba było utworzyć / odczytać projekt .NET.
Usuwanie .vscode mogło skutkować brakiem automatycznej konfiguracji Run.
Możliwe rozszerzenia:

Dodanie klas dla Autor, Wydawnictwo, Biblioteka (agregacja).
Przechowywanie w bazie danych / pliku.
Testy jednostkowe (xUnit, NUnit).
Dodanie interaktywności (menu, dodaj/usuń książkę).


7. Podsumowanie i wnioski
Projekt zrealizowany: zaimplementowano UML-owe relacje w kodzie.
Zdobyta umiejętność: mapowanie klasy abstrakcyjnej + dziedziczenie + polimorfizm.
Rekomendacja: w przyszłości zastosować refaktoryzację na moduły (szczególnie oddzielne pliki Ksiazka.cs, Powiesc.cs etc.), i wrzucić obsługę kolekcji (agregacja).
Dalsze poprawki: menu użytkownika i zapis/odczyt z pliku.


8. Technologie

-C# / .NET
-Platforma: .NET 6.0 lub nowszy



## Aktualizacja (25.03.2026)

- Naprawiono ostrzeżenia CS8618 dotyczące właściwości typu referencyjnego
- Dodano inicjalizację właściwości stringowych wartością `string.Empty`
- Poprawiono nazwę klasy `czasopismo` na `Czasopismo` (zgodnie z konwencją C#)

