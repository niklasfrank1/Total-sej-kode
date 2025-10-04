using System;
using System.IO;
using System.Collections.Generic;
using UdskrivGæsteliste;

public static class Program
{
    public static void Main()
    {
        // Initial guests
        List<Guest> initialGuests = new List<Guest>
        {
            new Guest("Niklas Frank", "UCL", DateTime.Now, true),
            new Guest("Tore Yoghurt", "UCL", DateTime.Now, true),
            new Guest("Senan Salah", "UCL", DateTime.Now, false),
            new Guest("Zilas Andersen", "UCL", DateTime.Now, true),
            new Guest("Nadia Jensen", "UCL", DateTime.Now, false),
            new Guest("Mathias Krogh", "UCL", DateTime.Now, true)

        };


        DataHandler dataHandler = new DataHandler("guestlist.txt");

        // Gem initial guests hvis filen ikke findes endnu
        if (!File.Exists("guestlist.txt"))
        {
            dataHandler.SaveGuests(initialGuests);
            Console.WriteLine("Guests saved to guestlist.txt");
            Console.ReadKey();
        }

        // Hardcoded employees (brugernavn,password)
        var employees = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "Niklas", "ucl" },
        { "Silas", "ucl" },
        { "Senan", "ucl" },
        { "Tore", "ucl" },
        { "Nadia", "ucl" },
        { "Mathias", "ucl" }
    };

        bool running = true;
        while (running)
        {
            Console.Clear();
            Console.WriteLine("===== MENU =====");
            Console.WriteLine("1 - Log ind som ANSAT (check ind)");
            Console.WriteLine("2 - Check ind som GÆST");
            Console.WriteLine("3 - Vis gæsteliste");
            Console.WriteLine("4 - Check ud");
            Console.WriteLine("0 - Afslut");
            Console.Write("Vælg: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    EmployeeCheckIn(employees, dataHandler);
                    break;

                case "2":
                    GuestCheckIn(dataHandler);
                    break;

                case "3":
                    Console.Clear();
                    Console.WriteLine("Gæsteliste:");
                    List<Guest> guests = dataHandler.LoadGuests();
                    foreach (Guest g in guests)
                    {
                        Console.WriteLine(g.MakeTitle());
                    }
                    Console.WriteLine();
                    Console.WriteLine("Tryk på en tast for at gå tilbage til menuen...");
                    Console.ReadKey();
                    break;

                case "4":
                    CheckOut(dataHandler, employees);
                    break;

                case "0":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Ugyldigt valg. Tryk på en tast for at prøve igen...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void EmployeeCheckIn(Dictionary<string, string> employees, DataHandler dataHandler)
    {
        Console.Clear();
        Console.WriteLine("--- Ansat login (check ind) ---");
        Console.Write("Brugernavn: ");
        string user = Console.ReadLine();
        Console.Write("Adgangskode: ");
        string pass = ReadPassword();

        if (employees.TryGetValue(user, out var correctPass) && correctPass == pass) 
        {
            Console.WriteLine("\nLogin OK");
            var guest = new Guest(user, "ANSAT", DateTime.Now, true); // ansatte får automatisk sikkerhedsfolder = true
            dataHandler.SaveGuest(guest);
            Console.WriteLine("Check-in registreret som ANSAT. Tryk en tast...");
            Console.ReadKey();
        }
        else
        {
            Console.WriteLine("\nForkert brugernavn/adgangskode. Tryk en tast...");
            Console.ReadKey();
        }
    }

    static void GuestCheckIn(DataHandler dataHandler)
    {
        Console.Clear();
        Console.WriteLine("--- Gæst check-in ---");
        Console.Write("Navn: ");
        string name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Ugyldigt navn. Tryk Enter...");
            Console.ReadKey();
            return;
        }

        Console.Write("Organisation (valgfri): ");
        string org = Console.ReadLine();

        // Spørg konkret om sikkerhedsfolder
        Console.Write("Har gæsten fået en sikkerhedsfolder? (j/n): ");
        string folderAnswer = Console.ReadLine()?.Trim().ToLower();
        bool hasSafetyFolder = folderAnswer != null && folderAnswer.StartsWith("j");

        var guest = new Guest(name, string.IsNullOrWhiteSpace(org) ? "GÆST" : org, DateTime.Now, hasSafetyFolder);
        dataHandler.SaveGuest(guest);

        Console.WriteLine(hasSafetyFolder
            ? "Gæst check-in registreret - sikkerhedsfolder udleveret. Tryk en tast..."
            : "Gæst check-in registreret - ingen sikkerhedsfolder udleveret. Tryk en tast...");
        Console.ReadKey();
    }

    // Check-out funktionalitet som fjerner den seneste post for et navn/organisation
    static void CheckOut(DataHandler dataHandler, Dictionary<string, string> employees)
    {
        Console.Clear();
        Console.WriteLine("--- Check ud ---");
        Console.WriteLine("1 - Ansat (login og fjern din seneste post)");
        Console.WriteLine("2 - Gæst (indtast navn og organisation for at fjerne din seneste post)");
        Console.WriteLine("0 - Tilbage");
        Console.Write("Vælg: ");
        string choice = Console.ReadLine();

        if (choice == "1")
        {
            Console.Clear();
            Console.WriteLine("--- Ansat logout (check ud) ---");
            Console.Write("Brugernavn: ");
            string user = Console.ReadLine();
            Console.Write("Adgangskode: ");
            string pass = ReadPassword();

            if (employees.TryGetValue(user, out var correctPass) && correctPass == pass)
            {
                bool removed = RemoveLatestEntry(dataHandler, user, "ANSAT");
                Console.WriteLine(removed ? "Din seneste post er fjernet. Tryk en tast..." : "Ingen post fundet til at fjerne. Tryk en tast...");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("Forkert login. Tryk en tast...");
                Console.ReadKey();
            }
        }
        else if (choice == "2")
        {
            Console.Clear();
            Console.WriteLine("--- Gæst check ud ---");
            Console.Write("Navn: ");
            string name = Console.ReadLine();
            Console.Write("Organisation (indtast eller tryk Enter for 'GÆST'): ");
            string org = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(org)) org = "GÆST";

            bool removed = RemoveLatestEntry(dataHandler, name, org);
            Console.WriteLine(removed ? "Din seneste post er fjernet. Tryk en tast..." : "Ingen post fundet til at fjerne. Tryk en tast...");
            Console.ReadKey();
        }
        else
        {
            // tilbage
        }
    }

    // Fjerner den seneste (sidste) linje i filen som matcher name + organisation.
    // Returnerer true hvis noget er fjernet.
    static bool RemoveLatestEntry(DataHandler dataHandler, string name, string organisation)
    {
        // Antag at DataHandler.LoadGuests læser alle poster i rækkefølge (ældre først)
        List<Guest> guests = dataHandler.LoadGuests();
        if (guests == null || guests.Count == 0) return false;

        // Find indeks for seneste match (sidste forekomst)
        int idx = -1;
        for (int i = guests.Count - 1; i >= 0; i--)
        {
            if (string.Equals(guests[i].Name, name, StringComparison.OrdinalIgnoreCase)
                && string.Equals(guests[i].Company, organisation, StringComparison.OrdinalIgnoreCase))
            {
                idx = i;
                break;
            }
        }

        if (idx == -1) return false;

        guests.RemoveAt(idx);

        // Gem hele listen tilbage (overskriver filen)
        dataHandler.SaveGuests(guests);
        return true;
    }

    // Simpelt password-input (viser stjerner)
    static string ReadPassword()
    {
        string pwd = "";
        ConsoleKeyInfo key;
        do
        {
            key = Console.ReadKey(true);
            if (key.Key != ConsoleKey.Enter)
            {
                if (key.Key == ConsoleKey.Backspace && pwd.Length > 0)
                {
                    pwd = pwd.Substring(0, pwd.Length - 1);
                    Console.Write("\b \b");
                }
                else if (key.Key != ConsoleKey.Backspace)
                {
                    pwd += key.KeyChar;
                    Console.Write("*");
                }
            }
        } while (key.Key != ConsoleKey.Enter);
        return pwd;
    }
}

