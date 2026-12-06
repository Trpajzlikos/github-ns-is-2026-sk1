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



























    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter.");
    Console.WriteLine("Jakoukoli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}