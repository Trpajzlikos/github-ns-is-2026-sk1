using System.Diagnostics;
string again = "a";

// Řídící cyklus programu
// ToLower() převede vstup na malá písmena, takže program pokračuje při zadání "a" i "A"  
// Jakýkoli jiný vstup program ukončí
while(again.ToLower() == "a" )
{
    // Vymazání konzole
    Console.Clear();
    
    // Hlavička programu
    Console.WriteLine("*************************************");
    Console.WriteLine("*******Generátor pseudonáhodných čísel********");
    Console.WriteLine("*************************************");
    Console.WriteLine("*********** Natálie Slabá *************");
    Console.WriteLine("*************************************");
    Console.WriteLine();
    Console.WriteLine();

// Počet generovných čísel (větších než 0)
    Console.Write("Zadejte počet generovaných čísel (přirozené číslo): ");
    int n;
    while(!int.TryParse(Console.ReadLine(), out n) || n <= 0) {
        Console.Write("Nezadali přirozené číslo. Zadejte počet čísel znovu: ");
    }

    // Načtení dolní meze
    Console.Write("Zadejte dolní mez (celé číslo): ");
    int lowerBound;
    while(!int.TryParse(Console.ReadLine(), out lowerBound)) {
        Console.Write("Nezadali jste celé číslo. Zadejte dolní mez znovu: ");
    }

    // Načtení horní meze
    Console.Write("Zadejte horní mez (celé číslo větší nebo rovno než dolní mez): ");
    int upperBound;
    while(!int.TryParse(Console.ReadLine(), out upperBound) || upperBound <= lowerBound) {
        Console.Write("Nezadali jste celé číslo nebo je horní mez menší než dolní mez. Zadejte horní mez znovu: ");
    }


    // Rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine("=============================");
    Console.WriteLine($"Počet čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound}");
    Console.WriteLine("=============================");
    Console.WriteLine();
    Console.WriteLine();

    // Zde budeme pokračovat konkrétním algoritmem
    
// Deklarce a alokace pole v paměti
int[]myRandNumbs = new int [n];

// inicislizace generátoru náhodných čísel
Random myRandNumb = new Random();
//Random myRandNumb = new Random(50);

// Generování náhodných čísel a jejich uložení do pole
Console.WriteLine("Vygenerovaná pseudonáhodná čísla:");
for (int i = 0; i < myRandNumbs.Length; i++)
{
    //
    myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound + 1);
    Console.Write($"{myRandNumbs[i]};");
}

//============================================
//seřazení pole pro bubble sort algoritmus
//============================================

//proměnné pro algoritmus a analýzu
long numberCompare = 0; //počet porovnání dvou prvků
long NumberChange = 0; // počet provedených výměn

// Stopky pro měření času řazení
// musíme použít systém diagnostics
Stopwatch myStopwatch = new Stopwatch();
myStopwatch.Start(); // spustíme stopky

// Vnější cyklus, který určuje počet průchodů tím polem. ( po n čísel stačí n-1 průchodů)
for (int i = 0; i < n - 1; i++)
{
    // Vnitřní cyklus, který porovnává sousední prvky a případně je prohazuje "probublává na konec"
    // neporcházíme již seřazené prvky("-i")
    for (int j = 0; j < n - 1 - i; j++)
    {// pokud levý prvek větší/menší prohodíme je

        if (myRandNumbs[j] > myRandNumbs[j + 1])
        {
            // Prohození hodnot pomocí promeěnné (trojúhelníková výměna)
            int tmp = myRandNumbs[j + 1];
            myRandNumbs[j + 1] = myRandNumbs[j];
            myRandNumbs[j] = tmp;
            numberCompare++; // znázornění počtu porovnání
            NumberChange++; // znazorněnípočtu výměn
            
        }
    }
}
myStopwatch.Stop(); // zastavíme stopky
 // výpis seřazeného pole
Console.WriteLine();
Console.WriteLine();
Console.WriteLine("==================================");
Console.WriteLine("Seřazená čísla pomocí algoritmu bubble sort:");
for (int i = 0; i < n; i++)
{
    Console.Write($"{myRandNumbs[i]};");
}

// Výpis počtu porovnání a výměn
Console.WriteLine();
Console.WriteLine("==================================");
Console.WriteLine($"Analýza algoritmu Bubble sort:");
Console.WriteLine($"Počet porovnání: {numberCompare}");
Console.WriteLine($"Počet výměn: {NumberChange}");
Console.WriteLine($"Čas potřebný na seřazení: {myStopwatch.Elapsed}");
Console.WriteLine("==================================");



    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stislněte klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakokouli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}
