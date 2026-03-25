namespace LabKsiazki
{
    internal class Program
    {
        public abstract class Ksiazka
        {
            public string Tytul { get; set; } = string.Empty;
            public string Autor { get; set; } = string.Empty;
            public int RokWydania { get; set; }
            public decimal Cena { get; set; }
            public int IloscStron { get; set; }


            public abstract void WypiszInformacje();
        }
        public class Powiesc : Ksiazka
        {
            public string Gatunek { get; set; } = string.Empty; //np. fantasy, kryminał, romans
            public bool JestCzesciaSerii { get; set; }

            public override void WypiszInformacje()
            {
                Console.WriteLine($"Tytuł: {Tytul}");
                Console.WriteLine($"Autor: {Autor}");
                Console.WriteLine($"Rok wydania: {RokWydania}");
                Console.WriteLine($"Cena: {Cena} zł");
                Console.WriteLine($"Ilość stron: {IloscStron}");
                Console.WriteLine($"Gatunek: {Gatunek}");
                Console.WriteLine($"Czy jest częścią serii: {(JestCzesciaSerii ? "Tak" : "Nie")}"); 
            }

        }
        public class Czasopismo : Ksiazka
        {
            public string Tematyka { get; set; } = string.Empty; //np. naukowe, modowe, sportowe
            public int NumerWydania { get; set; }
            public bool JestToWydanieSpecjalne { get; set; }

            public override void WypiszInformacje()
            {
                Console.WriteLine($"Tytuł: {Tytul}");
                Console.WriteLine($"Autor: {Autor}");
                Console.WriteLine($"Rok wydania: {RokWydania}");
                Console.WriteLine($"Cena: {Cena} zł");
                Console.WriteLine($"Ilość stron: {IloscStron}");
                Console.WriteLine($"Tematyka: {Tematyka}");
                Console.WriteLine($"Numer wydania: {NumerWydania}");
                Console.WriteLine($"Czy jest to wydanie specjalne: {(JestToWydanieSpecjalne ? "Tak" : "Nie")}");    
            }
        }
        public class PodrecznikAkademicki : Ksiazka
        {
            public string Dziedzina { get; set; } = string.Empty; //np. matematyka, historia, biologia
            public string PoziomTrudnosci { get; set; } = string.Empty; //np. podstawowy, średniozaawansowany, zaawansowany
            public bool ZawieraMaterialyOnline { get; set; }

            public override void WypiszInformacje()
            {
                Console.WriteLine($"Tytuł: {Tytul}");
                Console.WriteLine($"Autor: {Autor}");
                Console.WriteLine($"Rok wydania: {RokWydania}");
                Console.WriteLine($"Cena: {Cena} zł");
                Console.WriteLine($"Ilość stron: {IloscStron}");
                Console.WriteLine($"Dziedzina: {Dziedzina}");
                Console.WriteLine($"Poziom trudności: {PoziomTrudnosci}");
                Console.WriteLine($"Czy zawiera materiały online: {(ZawieraMaterialyOnline ? "Tak" : "Nie")}");    
            }
    }
    static void Main(string[] args)
        {
            Powiesc powiesc = new Powiesc
            {
                Tytul = "Wiedźmin",
                Autor = "Andrzej Sapkowski",
                RokWydania = 1990,
                Cena = 39.99m,
                IloscStron = 350,
                Gatunek = "Fantasy",
                JestCzesciaSerii = true
            };

            Czasopismo Czasopismo = new Czasopismo
            {
                Tytul = "National Geographic",
                Autor = "Różni autorzy",
                RokWydania = 2024,
                Cena = 19.99m,
                IloscStron = 100,
                Tematyka = "Naukowe",
                NumerWydania = 5,
                JestToWydanieSpecjalne = false
            };

            PodrecznikAkademicki podrecznik = new PodrecznikAkademicki
            {
                Tytul = "Matematyka dla początkujących",
                Autor = "Jan Kowalski",
                RokWydania = 2022,
                Cena = 49.99m,
                IloscStron = 200,
                Dziedzina = "Matematyka",
                PoziomTrudnosci = "Podstawowy",
                ZawieraMaterialyOnline = true
            };

            // Wypisanie informacji o książkach
            powiesc.WypiszInformacje();
            Czasopismo.WypiszInformacje();
            podrecznik.WypiszInformacje();

            Console.ReadLine();
            
        }
    }
}

    