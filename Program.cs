//Rubrik

Console.WriteLine("=== Valutaomvandlare ===\n");

 // 1. Be användaren ange summa i SEK
        Console.Write("Ange summa i SEK: ");
        double sekBelopp;

        // Kontrollera att inmatningen är giltig
        if (!double.TryParse(Console.ReadLine(), out sekBelopp))
        {
            Console.WriteLine("Ogiltig inmatning. Vänligen ange ett numeriskt värde.");
            return;
        }

        // 2. Visa tillgängliga valutor
        Console.WriteLine("\nTillgängliga valutor:");
        Console.WriteLine("1. EUR (Euro)");
        Console.WriteLine("2. USD (Amerikanska dollar)");
        Console.WriteLine("3. GBP (Brittiska pund)");
        Console.WriteLine("4. JPY (Japanska yen)");

        // 3. Be användaren välja valuta
        Console.Write("\nVälj valuta (skriv t.ex. EUR, USD, GBP eller JPY): ");
        string valuta = Console.ReadLine().ToUpper();

        double omvandlatBelopp = 0;
        double kurs = 0;

        // 4. Använd switch-sats för att välja rätt växelkurs
        switch (valuta)
        {
            case "EUR":
                kurs = 0.09;
                omvandlatBelopp = sekBelopp * kurs;
                break;

            case "USD":
                kurs = 0.11; 
                omvandlatBelopp = sekBelopp * kurs;
                break;

            case "GBP":
                kurs = 0.08; 
                omvandlatBelopp = sekBelopp * kurs;
                break;

            case "JPY":
                kurs = 16.08;
                omvandlatBelopp = sekBelopp * kurs;
                break;

            default:
                Console.WriteLine("Okänd valuta. Programmet avslutas.");
                return;
        }

        // 5. Visa resultatet
        Console.WriteLine($"\n{sekBelopp} SEK motsvarar {omvandlatBelopp:F2} {valuta}.");

        // Vänta på användarens tangenttryckning innan avslut
        Console.WriteLine("\nTryck på valfri tangent för att avsluta...");
        Console.ReadKey();