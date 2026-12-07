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
        // Počet golfových kol (1 až 100)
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

    // Meze počtu ran v jednom kole (podle zadání 55 až 110)
    int lowerBound = 55;
    int upperBound = 110;

    // Rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine("=============================");
    Console.WriteLine($"Počet kol: {n}; Nejméně ran: {lowerBound}; Nejvíce ran: {upperBound}");
    Console.WriteLine("=============================");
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