// Nastavení kódování, aby se správně zobrazovala čeština a znak █ v grafu
Console.OutputEncoding = System.Text.Encoding.UTF8;

string again = "a";

// Řídící cyklus programu
// ToLower() převede vstup na malá písmena, takže program pokračuje při zadání "a" i "A"
// Jakýkoli jiný vstup program ukončí
while(again.ToLower() == "a")
{
    // Vymazání konzole
    Console.Clear();

    // Hlavička programu (zeleně jako golfový trávník)
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("*************************************");
    Console.WriteLine("*********** Golfový deník ***********");
    Console.WriteLine("*************************************");
    Console.WriteLine("*********** Natálie Slabá ***********");
    Console.WriteLine("*************************************");
    Console.ResetColor();
    Console.WriteLine();
    Console.WriteLine();
        // Počet golfových kol 
    Console.Write("Zadejte počet odehraných kol (1–100): ");
    int n;
    while(!int.TryParse(Console.ReadLine(), out n) || n < 1 || n > 100)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("Nezadali jste celé číslo od 1 do 100. Zadejte počet kol znovu: ");
        Console.ResetColor();
    }

    // Způsob zadání výsledků
    Console.WriteLine();
    Console.WriteLine("Jak chcete výsledky zadat?");
    Console.WriteLine("  1 = zapíšu počty ran sama");
    Console.WriteLine("  2 = nechám je náhodně vygenerovat");
    Console.Write("Vaše volba (1 nebo 2): ");
    int volba;
    while(!int.TryParse(Console.ReadLine(), out volba) || (volba != 1 && volba != 2))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("Nezadali jste 1 ani 2. Zadejte volbu znovu: ");
        Console.ResetColor();
    }

    // Meze počtu ran v jednom kole 
    int lowerBound = 55;
    int upperBound = 110;

    // Rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine("=============================");
    Console.WriteLine($"Počet kol: {n}; Nejméně ran: {lowerBound}; Nejvíce ran: {upperBound}");
    Console.WriteLine("=============================");
    Console.WriteLine();
    // Deklarace a alokace pole v paměti
    // myRounds[0] = počet ran v 1. kole, myRounds[1] = počet ran ve 2. kole, ...
    int[] myRounds = new int[n];

    if (volba == 1)
    {
        // Ruční zadání – každé kolo načteme a zkontrolujeme rozsah
        for (int i = 0; i < myRounds.Length; i++)
        {
            Console.Write($"Počet ran v {i + 1}. kole: ");
            int rany;
            while(!int.TryParse(Console.ReadLine(), out rany) || rany < lowerBound || rany > upperBound)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write($"Počet ran musí být celé číslo od {lowerBound} do {upperBound}. Zadejte znovu: ");
                Console.ResetColor();
            }
            myRounds[i] = rany;
        }
    }
    else
    {
        // Inicializace generátoru náhodných čísel
        Random myRandNumb = new Random();

        // Generování náhodných počtů ran a jejich uložení do pole
        for (int i = 0; i < myRounds.Length; i++)
        {
            myRounds[i] = myRandNumb.Next(lowerBound, upperBound + 1);
        }
    }

    // Výpis evidence – 5 kol na jeden řádek
    Console.WriteLine();
    Console.WriteLine("Evidence golfových kol:");
    for (int i = 0; i < myRounds.Length; i++)
    {
        Console.Write($"{i + 1,3}. kolo: {myRounds[i],3}    ");

        // po každém pátém kole odřádkujeme
        if ((i + 1) % 5 == 0)
        {
            Console.WriteLine();
        }
    }
    Console.WriteLine();


    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter.");
    Console.WriteLine("Jakoukoli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}