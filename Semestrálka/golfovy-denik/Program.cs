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

    // Zadání počtu ran – každé kolo načteme a zkontrolujeme rozsah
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

    // Hledání maxima a minima, jejich prvních pozic a součtu všech ran
    int max = myRounds[0];
    int min = myRounds[0];
    int posMax = 0; // pozice prvního maxima
    int posMin = 0; // pozice prvního minima
    int soucet = 0; // součet všech ran (pro průměr)

    for (int i = 0; i < n; i++)
    {
        // přičteme rány z i-tého kola do součtu
        soucet += myRounds[i];

        // zjišťujeme, zda i-tý prvek není větší než aktuální maximum
        if (myRounds[i] > max)
        {
            max = myRounds[i];
            posMax = i;
        }

        // zjišťujeme, zda i-tý prvek není menší než aktuální minimum
        if (myRounds[i] < min)
        {
            min = myRounds[i];
            posMin = i;
        }
    }

    // Aritmetický průměr – (double), aby se neztratila desetinná místa
    double prumer = (double)soucet / n;

    // Výpis výsledků (pozice + 1, protože kola číslujeme od 1, ale pole od 0)
    Console.WriteLine();
    Console.WriteLine("==============================================");
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Nejlepší výsledek (minimum): {min} ran – poprvé v {posMin + 1}. kole");
    Console.ResetColor();
    Console.WriteLine($"Průměr ze všech kol: {prumer:F2} ran");
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Nejhorší výsledek (maximum): {max} ran – poprvé v {posMax + 1}. kole");
    Console.ResetColor();

    // Stejný výsledek může padnout ve více kolech – vypíšeme všechna
    Console.Write("Kola s nejlepším výsledkem: ");
    for (int i = 0; i < n; i++)
    {
        if (myRounds[i] == min)
        {
            Console.Write($"{i + 1}. ");
        }
    }
    Console.WriteLine();

    Console.Write("Kola s nejhorším výsledkem: ");
    for (int i = 0; i < n; i++)
    {
        if (myRounds[i] == max)
        {
            Console.Write($"{i + 1}. ");
        }
    }
    Console.WriteLine();

    // Golfové srovnání průměru s parem hřiště (běžně 72)
    int par = 72;
    if (prumer > par)
    {
        Console.WriteLine($"Oproti paru {par} hraji v průměru o {prumer - par:F2} ran víc.");
    }
    else
    {
        Console.WriteLine($"Oproti paru {par} hraji v průměru o {par - prumer:F2} ran méně. Skvělé!");
    }
    Console.WriteLine("==============================================");
    // Graf počtu ran – jeden řádek = jedno kolo
    // Graf začíná na 50 ranách, jeden znak █ = 1 rána
    Console.WriteLine();
    Console.WriteLine("Graf počtu ran v jednotlivých kolech:");

    // Legenda grafu
    Console.ForegroundColor = ConsoleColor.Green;
    Console.Write("█ nejlepší   ");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("█ pod průměrem   ");
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("█ nad průměrem   ");
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("█ nejhorší");
    Console.ResetColor();
    Console.WriteLine();

    for (int i = 0; i < n; i++)
    {
        Console.Write($"{i + 1,3}. kolo | ");

        // výběr barvy sloupce podle výsledku
        if (myRounds[i] == min)
        {
            Console.ForegroundColor = ConsoleColor.Green;
        }
        else if (myRounds[i] == max)
        {
            Console.ForegroundColor = ConsoleColor.Red;
        }
        else if (myRounds[i] < prumer)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
        }

        // délka sloupce = počet ran − 50, aby se graf vešel na obrazovku
        for (int j = 0; j < myRounds[i] - 50; j++)
        {
            Console.Write("█");
        }

        Console.ResetColor();
        Console.WriteLine($" {myRounds[i]}");
    }

    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter.");
    Console.WriteLine("Jakoukoli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}