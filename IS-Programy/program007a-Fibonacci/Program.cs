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
    Console.WriteLine("*******Generátor - Fibonacci postup********");
    Console.WriteLine("*************************************");
    Console.WriteLine("*********** Natálie Slabá *************");
    Console.WriteLine("*************************************");
    Console.WriteLine();
    Console.WriteLine();

// Počet generovných čísel (větších než 0)
    Console.Write("Zadejte počet generovaných čísel (přirozené číslo): ");
    int n;
    while(!int.TryParse(Console.ReadLine(), out n) || n <= 0) 
    {
        Console.Write("Nezadali přirozené číslo. Zadejte počet čísel znovu: ");
    }

    // Načtení dolní meze
    Console.Write("Zadejte dolní mez (celé číslo): ");
    int lowerBound;
    while(!int.TryParse(Console.ReadLine(), out lowerBound))
    {
        Console.Write("Nezadali jste celé číslo. Zadejte dolní mez znovu: ");
    }

    // Načtení horní meze
    Console.Write("Zadejte horní mez (celé číslo větší nebo rovno než dolní mez): ");
    int upperBound;
    while(!int.TryParse(Console.ReadLine(), out upperBound) || upperBound <= lowerBound) 
    {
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

//hledání maxima a minima, a jejich prvních pozic
int max = myRandNumbs [0];
int min = myRandNumbs [0];
int posMax = 0; //pozice prvního maxima
int posMin = 0; //pozice prvního minima

for (int i = 1; i < n; i++)
    {
        //zjišťujeme maximum zda Itý prvek není větší než aktualní maximum
        if (myRandNumbs[i] > max)
        {
            max = myRandNumbs[i];
            posMax = i;
        }
    }
    //zjišťujeme minimum zda Itý prvek není menší než aktualní minimum
    for (int i = 1; i < n; i++)
    {
        if (myRandNumbs[i] < min)
        {
            min = myRandNumbs[i];
            posMin = i;
        }
    }


Console.WriteLine();
 Console.WriteLine("==============================================");
 Console.WriteLine($"Maximum: {max}");
 Console.WriteLine($"Pozice prvního maxima: {posMax}");
 Console.WriteLine($"Minimum: {min}");
 Console.WriteLine($"Pozice prvního minima: {posMin}");

// Fibonacciho posloupnost podle hodnoty maxima
Console.WriteLine();
Console.WriteLine("==============================");
Console.WriteLine("Fibonacciho posloupnost:");

if (max <= 0)
{
    Console.WriteLine("Pro nekladný počet nelze posloupnost vygenerovat.");
}
else if (max == 1)
{
    Console.WriteLine("0");
}
else
{
    int pocetClenu = max;

    // Omezení kvůli rozsahu datového typu long
    if (pocetClenu > 92)
    {
        Console.WriteLine("Lze vypsat nejvýše prvních 92 členů.");
        pocetClenu = 92;
    }

    long predchozi = 0;
    long aktualni = 1;

    Console.WriteLine($"Počet členů: {pocetClenu}");

    for (int i = 0; i < pocetClenu; i++)
    {
        Console.Write(predchozi);

        if (i < pocetClenu - 1)
        {
            Console.Write(", ");

            long dalsi = predchozi + aktualni;
            predchozi = aktualni;
            aktualni = dalsi;
        }
    }

    Console.WriteLine();
}

    Console.WriteLine();
    
    Console.WriteLine();


    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stislněte klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakokouli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}
