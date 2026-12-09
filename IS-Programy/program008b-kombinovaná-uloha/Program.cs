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
    Console.WriteLine("****** Kombinovaná úloha 008b *******");
    Console.WriteLine("*************************************");
    Console.WriteLine("*********** Tomáš Žižka *************");
    Console.WriteLine("*************************************");
    Console.WriteLine();
    Console.WriteLine();

    // Počet generovaných čísel (větší než nula)
    Console.Write("Zadejte počet generovaných čísel (přirozené číslo): ");
    int n;
    while(!int.TryParse(Console.ReadLine(), out n) || n <= 0) {
        Console.Write("Nezadali jste přirozené číslo. Zadejte počet čísel znovu: ");
    }

    // Načtení dolní meze
    Console.Write("Zadejte dolní mez (celé číslo): ");
    int lowerBound;
    while(!int.TryParse(Console.ReadLine(), out lowerBound)) {
        Console.Write("Nezadali jste celé číslo. Zadejte dolní mez znovu: ");
    }

    // Načtení horní meze
    Console.Write("Zadejte horní mez (celé číslo větší nebo rovno hodnotě dolní meze): ");
    int upperBound;
    while(!int.TryParse(Console.ReadLine(), out upperBound) || upperBound < lowerBound) {
        Console.Write("Nezadali jste celé číslo větší nebo rovno hodnotě dolní meze. Zadejte horní mez znovu: ");
    }

    // Rekapitulace zadaných vstupních hodnot
    Console.WriteLine();
    Console.WriteLine("=============================");
    Console.WriteLine($"Počet čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound};");
    Console.WriteLine("=============================");
    Console.WriteLine();

    // Deklarace a alokace pole v paměti
    int[] myRandNumbs = new int[n];

    // Inicializace generátoru nahodných čísel
    Random myRandNumb = new Random();
    // Random myRandNumb = new Random(50);

    // Generování náhodných čísel a jejich uložení do pole
    Console.WriteLine("Náhodná čísla:");
    for(int i = 0; i < myRandNumbs.Length; i++)
    {
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound+1);
        Console.Write($"{myRandNumbs[i]}; ");
    }
    Console.WriteLine();
    Console.WriteLine();

    // ===============================================
    // Seřazení pole pomocí Bubble sortu - SESTUPNĚ
    // ===============================================

    // Vnější cyklus: určuje počet průchodů polem (pro n prvků stačí n-1 průchodů)
    for(int i = 0; i < n - 1; i++)
    {
        // Vnitřní cyklus: porovnává sousední prvky a NEJMENŠÍ prvek probublává na konec
        // Neprocházíme již seřazené prvky ("- i")
        for(int j = 0; j < n - 1 - i; j++)
        {
            // SESTUPNĚ: pokud je levý prvek MENŠÍ než pravý, prohodíme je
            // (oproti vzestupnému řazení stačí otočit znaménko > na <)
            if(myRandNumbs[j] < myRandNumbs[j+1])
            {
                // Prohození hodnot pomocí pomocné proměnné (tzv. trojúhelníková výměna)
                int tmp = myRandNumbs[j+1];
                myRandNumbs[j+1] = myRandNumbs[j];
                myRandNumbs[j] = tmp;
            }
        }
    }

    // Výpis seřazeného pole
    Console.WriteLine("Seřazená čísla pomocí metody Bubble sort:");
    for(int i = 0; i < n; i++)
    {
        Console.Write($"{myRandNumbs[i]}; ");
    }
    Console.WriteLine();
    Console.WriteLine();

    // ===============================================
    // Určení druhého největšího čísla
    // ===============================================

    // Pole je seřazené sestupně, takže největší číslo je na indexu 0.
    // Druhé největší číslo je PRVNÍ číslo, které je menší než to největší.
    // Pozor: největší číslo se může opakovat, např. 14; 14; 12; ... -> druhé největší je 12
    int max = myRandNumbs[0];
    int secondMax = 0;
    bool secondMaxFound = false;

    for(int i = 1; i < n; i++)
    {
        if(myRandNumbs[i] < max)
        {
            secondMax = myRandNumbs[i];
            secondMaxFound = true;
            break; // Našli jsme ho, dál už hledat nemusíme
        }
    }

    if(!secondMaxFound)
    {
        // Nastane, když je v poli jen jedno číslo nebo jsou všechna čísla stejná
        Console.WriteLine("Druhé největší číslo neexistuje (všechna čísla jsou stejná), obrazec nelze vykreslit.");
    }
    else
    {
        Console.WriteLine($"Druhé největší číslo je {secondMax}.");
        Console.WriteLine();

        // ===============================================
        // Vykreslení obrazce
        // Výška i šířka obrazce = druhé největší číslo
        // Horní 2 řádky a dolní 2 řádky jsou plné,
        // prostřední řádky mají hvězdičku jen na začátku a na konci
        // ===============================================

        int size = secondMax;

        if(size <= 0)
        {
            // Obrazec s nulovou nebo zápornou velikostí nakreslit nejde
            Console.WriteLine($"Velikost obrazce musí být kladná, ale druhé největší číslo je {size}. Obrazec nelze vykreslit.");
        }
        else
        {
            Console.WriteLine("Obrazec:");
            Console.WriteLine();

            // Cyklus přes řádky (výška)
            for(int row = 0; row < size; row++)
            {
                // Cyklus přes sloupce (šířka)
                for(int col = 0; col < size; col++)
                {
                    // Hvězdička se kreslí:
                    // - v prvních dvou řádcích (row < 2)
                    // - v posledních dvou řádcích (row >= size - 2)
                    // - v prvním sloupci (col == 0)
                    // - v posledním sloupci (col == size - 1)
                    if(row < 2 || row >= size - 2 || col == 0 || col == size - 1)
                    {
                        Console.Write("*");
                    }
                    else
                    {
                        Console.Write(" ");
                    }
                }
                Console.WriteLine(); // Konec řádku
            }
        }
    }

    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakoukoli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}
