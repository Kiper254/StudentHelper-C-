using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

class Program
{
    class Zadanie
    {
        public string Opis { get; set; }
        public bool Wykonane { get; set; }

        public Zadanie(string opis, bool wykonane = false)
        {
            Opis = opis;
            Wykonane = wykonane;
        }
    }

    class Ocena
    {
        public string Przedmiot { get; set; }
        public double Wartosc { get; set; }

        public Ocena(string przedmiot, double wartosc)
        {
            Przedmiot = przedmiot;
            Wartosc = wartosc;
        }
    }

    class Wydarzenie
    {
        public DateTime Data { get; set; }
        public string Opis { get; set; }

        public Wydarzenie(DateTime data, string opis)
        {
            Data = data;
            Opis = opis;
        }
    }

    class Lekcja
    {
        public string Dzien { get; set; }
        public string Przedmiot { get; set; }
        public string Godzina { get; set; }

        public Lekcja(string dzien, string przedmiot, string godzina)
        {
            Dzien = dzien;
            Przedmiot = przedmiot;
            Godzina = godzina;
        }
    }

    static List<Zadanie> zadania = new();
    static List<Ocena> oceny = new();
    static List<Wydarzenie> wydarzenia = new();
    static List<Lekcja> plan = new();
    static string nazwaPliku = "asystent_dane.txt";

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Witaj w Szkolnym Asystencie!");
        Console.Write("Podaj swoje imię: ");
        string imie = Console.ReadLine()?.Trim() ?? "";

        nazwaPliku = !string.IsNullOrWhiteSpace(imie)
            ? $"asystent_{imie}.txt"
            : "asystent_dane.txt";

        Console.WriteLine($"Cześć, {(string.IsNullOrWhiteSpace(imie) ? "Użytkowniku" : imie)}! Zaczynajmy.");

        WczytajDaneZPliku();

        while (true)
        {
            Console.WriteLine(@"
====== MENU GŁÓWNE ======
1. Plan lekcji
2. Lista zadań domowych
3. Oceny
4. Kalendarz wydarzeń
5. Przypomnienia
6. Statystyki
7. Zapisz dane
8. Wyjście
=========================
");

            string wybor = Console.ReadLine()?.Trim() ?? "";

            switch (wybor)
            {
                case "1": MenuPlanLekcji(); ClearConsole(); break;
                case "2": MenuZadania(); ClearConsole(); break;
                case "3": MenuOceny(); ClearConsole(); break;
                case "4": MenuWydarzenia(); ClearConsole(); break;
                case "5": Przypomnienia(); ClearConsole(); break;
                case "6": Statystyki(); ClearConsole(); break;
                case "7": ZapiszDaneDoPliku(); ClearConsole(); break;
                case "8":
                    Console.WriteLine($"Do zobaczenia, {(string.IsNullOrWhiteSpace(imie) ? "Użytkowniku" : imie)}!");
                    ZapiszDaneDoPliku();
                    return;
                default:
                    Console.WriteLine("Nieprawidłowa opcja!");
                    break;
            }
        }
    }

    // ======== PLAN LEKCJI ========
    static void MenuPlanLekcji()
    {
        Console.WriteLine("PLAN LEKCJI:");
        Console.WriteLine("1. Dodaj lekcję");
        Console.WriteLine("2. Usuń lekcję");
        Console.WriteLine("3. Pokaż plan");

        string wybor = Console.ReadLine()?.Trim() ?? "";

        switch (wybor)
        {
            case "1":
                Console.Write("Dzień: ");
                string dzien = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Przedmiot: ");
                string przedmiot = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Godzina: ");
                string godzina = Console.ReadLine()?.Trim() ?? "";

                if (!string.IsNullOrWhiteSpace(dzien) &&
                    !string.IsNullOrWhiteSpace(przedmiot) &&
                    !string.IsNullOrWhiteSpace(godzina))
                {
                    plan.Add(new Lekcja(dzien, przedmiot, godzina));
                    Console.WriteLine("Dodano lekcję.");
                }
                else Console.WriteLine("Nieprawidłowe dane.");
                break;

            case "2":
                if (plan.Count == 0) { Console.WriteLine("Plan jest pusty."); return; }
                for (int i = 0; i < plan.Count; i++)
                    Console.WriteLine($"{i + 1}. {plan[i].Dzien} - {plan[i].Przedmiot} ({plan[i].Godzina})");

                Console.Write("Którą lekcję usunąć? ");
                if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= plan.Count)
                {
                    plan.RemoveAt(idx - 1);
                    Console.WriteLine("Usunięto lekcję.");
                }
                else Console.WriteLine("Nieprawidłowy numer.");
                break;

            case "3":
                if (plan.Count == 0) Console.WriteLine("Plan jest pusty.");
                else foreach (var lekcja in plan)
                        Console.WriteLine($"{lekcja.Dzien}: {lekcja.Przedmiot} o {lekcja.Godzina}");
                break;

            default:
                Console.WriteLine("Nieprawidłowa opcja.");
                break;
        }
    }

    // ======== ZADANIA DOMOWE ========
    static void MenuZadania()
    {
        Console.WriteLine("ZADANIA DOMOWE:");
        Console.WriteLine("1. Dodaj zadanie");
        Console.WriteLine("2. Oznacz jako wykonane");
        Console.WriteLine("3. Pokaż wszystkie");

        string wybor = Console.ReadLine()?.Trim() ?? "";

        switch (wybor)
        {
            case "1":
                Console.Write("Opis zadania: ");
                string opis = Console.ReadLine()?.Trim() ?? "";
                if (!string.IsNullOrWhiteSpace(opis))
                {
                    zadania.Add(new Zadanie(opis));
                    Console.WriteLine("Dodano zadanie.");
                }
                else Console.WriteLine("Opis nie może być pusty.");
                break;

            case "2":
                if (zadania.Count == 0) { Console.WriteLine("Brak zadań."); return; }
                for (int i = 0; i < zadania.Count; i++)
                    Console.WriteLine($"{i + 1}. {zadania[i].Opis} ({(zadania[i].Wykonane ? "✅" : "❌")})");

                Console.Write("Które zadanie wykonałeś? ");
                if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= zadania.Count)
                {
                    zadania[index - 1].Wykonane = true;
                    Console.WriteLine("Zadanie oznaczone jako wykonane.");
                }
                else Console.WriteLine("Nieprawidłowy numer.");
                break;

            case "3":
                if (zadania.Count == 0) Console.WriteLine("Brak zadań.");
                else foreach (var z in zadania)
                        Console.WriteLine($"- {z.Opis} ({(z.Wykonane ? "✅" : "❌")})");
                break;

            default:
                Console.WriteLine("Nieprawidłowa opcja.");
                break;
        }
    }

    // ======== OCENY ========
    static void MenuOceny()
    {
        Console.WriteLine("OCENY:");
        Console.WriteLine("1. Dodaj ocenę");
        Console.WriteLine("2. Pokaż wszystkie");
        Console.WriteLine("3. Średnia ocen");

        string wybor = Console.ReadLine()?.Trim() ?? "";

        switch (wybor)
        {
            case "1":
                Console.Write("Przedmiot: ");
                string przedmiot = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Ocena (np. 4.5): ");
                string input = Console.ReadLine()?.Replace(',', '.') ?? "";

                if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double ocena))
                {
                    oceny.Add(new Ocena(przedmiot, ocena));
                    Console.WriteLine("Dodano ocenę.");
                }
                else Console.WriteLine("Nieprawidłowe dane.");
                break;

            case "2":
                if (oceny.Count == 0) Console.WriteLine("Brak ocen.");
                else foreach (var o in oceny) Console.WriteLine($"{o.Przedmiot}: {o.Wartosc}");
                break;

            case "3":
                if (oceny.Count > 0)
                    Console.WriteLine($"Średnia ocen: {oceny.Average(o => o.Wartosc):F2}");
                else Console.WriteLine("Brak ocen.");
                break;

            default:
                Console.WriteLine("Nieprawidłowa opcja.");
                break;
        }
    }

    // ======== WYDARZENIA ========
    static void MenuWydarzenia()
    {
        Console.WriteLine("KALENDARZ WYDARZEŃ:");
        Console.WriteLine("1. Dodaj wydarzenie");
        Console.WriteLine("2. Pokaż wydarzenia");

        string wybor = Console.ReadLine()?.Trim() ?? "";

        switch (wybor)
        {
            case "1":
                Console.Write("Data (rrrr-mm-dd): ");
                string dataStr = Console.ReadLine()?.Trim() ?? "";
                if (DateTime.TryParse(dataStr, out DateTime data))
                {
                    Console.Write("Opis: ");
                    string opis = Console.ReadLine()?.Trim() ?? "";
                    if (!string.IsNullOrWhiteSpace(opis))
                    {
                        wydarzenia.Add(new Wydarzenie(data, opis));
                        Console.WriteLine("Dodano wydarzenie.");
                    }
                    else Console.WriteLine("Opis nie może być pusty.");
                }
                else Console.WriteLine("Nieprawidłowy format daty.");
                break;

            case "2":
                if (wydarzenia.Count == 0) Console.WriteLine("Brak wydarzeń.");
                else foreach (var w in wydarzenia.OrderBy(w => w.Data))
                        Console.WriteLine($"{w.Data:yyyy-MM-dd}: {w.Opis}");
                break;

            default:
                Console.WriteLine("Nieprawidłowa opcja.");
                break;
        }
    }

    // ======== PRZYPOMNIENIA ========
    static void Przypomnienia()
    {
        DateTime dzis = DateTime.Now.Date;
        var nadchodzace = wydarzenia.Where(w => w.Data > dzis && w.Data <= dzis.AddDays(7)).ToList();

        if (nadchodzace.Count == 0)
            Console.WriteLine("Brak przypomnień na najbliższy tydzień.");
        else
            foreach (var w in nadchodzace)
                Console.WriteLine($"{w.Data:yyyy-MM-dd}: {w.Opis}");
    }

    // ======== STATYSTYKI ========
    static void Statystyki()
    {
        Console.WriteLine("STATYSTYKI:");
        Console.WriteLine($"Liczba zadań: {zadania.Count}, wykonane: {zadania.Count(z => z.Wykonane)}");
        Console.WriteLine($"Liczba ocen: {oceny.Count}");
        if (oceny.Count > 0)
            Console.WriteLine($"Średnia ocen: {oceny.Average(o => o.Wartosc):F2}");
    }

    // ======== ZAPIS / ODCZYT ========
    static void ZapiszDaneDoPliku()
    {
        using var sw = new StreamWriter(nazwaPliku);
        sw.WriteLine("[ZADANIA]");
        foreach (var z in zadania)
            sw.WriteLine($"{Escape(z.Opis)};{z.Wykonane}");

        sw.WriteLine("[OCENY]");
        foreach (var o in oceny)
            sw.WriteLine($"{Escape(o.Przedmiot)};{o.Wartosc}");

        sw.WriteLine("[WYDARZENIA]");
        foreach (var w in wydarzenia)
            sw.WriteLine($"{w.Data:yyyy-MM-dd};{Escape(w.Opis)}");

        sw.WriteLine("[PLAN]");
        foreach (var l in plan)
            sw.WriteLine($"{Escape(l.Dzien)};{Escape(l.Przedmiot)};{Escape(l.Godzina)}");

        Console.WriteLine($"Dane zapisane do pliku: {nazwaPliku}");
    }

    static void WczytajDaneZPliku()
    {
        if (!File.Exists(nazwaPliku))
        {
            Console.WriteLine("Brak pliku z danymi.");
            return;
        }

        zadania.Clear(); oceny.Clear(); wydarzenia.Clear(); plan.Clear();
        string sekcja = "";

        foreach (var lineRaw in File.ReadAllLines(nazwaPliku))
        {
            string line = lineRaw.Trim();
            if (string.IsNullOrEmpty(line)) continue;
            if (line.StartsWith("[")) { sekcja = line; continue; }

            var dane = line.Split(';');
            switch (sekcja)
            {
                case "[ZADANIA]":
                    if (dane.Length >= 2)
                        zadania.Add(new Zadanie(Unescape(dane[0]), bool.TryParse(dane[1], out bool wyk) && wyk));
                    break;

                case "[OCENY]":
                    if (dane.Length >= 2 && double.TryParse(dane[1].Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double oc))
                        oceny.Add(new Ocena(Unescape(dane[0]), oc));
                    break;

                case "[WYDARZENIA]":
                    if (dane.Length >= 2 && DateTime.TryParse(dane[0], out DateTime data))
                        wydarzenia.Add(new Wydarzenie(data, Unescape(string.Join(";", dane.Skip(1)))));
                    break;

                case "[PLAN]":
                    if (dane.Length >= 3)
                        plan.Add(new Lekcja(Unescape(dane[0]), Unescape(dane[1]), Unescape(dane[2])));
                    break;
            }
        }

        Console.WriteLine($"Dane wczytane z pliku: {nazwaPliku}");
    }

    // ======== Pomocnicze ========
    static string Escape(string s) => s.Replace("\\", "\\\\").Replace(";", "\\;");
    static string Unescape(string s) => s.Replace("\\;", ";").Replace("\\\\", "\\");

    static void ClearConsole()
    {
        try { Console.Clear(); }
        catch (Exception ex) { Console.WriteLine($"Błąd czyszczenia konsoli: {ex.Message}"); }
    }
}
