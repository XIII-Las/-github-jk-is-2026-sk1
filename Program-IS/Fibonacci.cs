using System;

class Program
{
    static void Main()
    {
        Random rnd = new Random();

        Console.Write("Zadej pocet cisel: ");
        int pocet = int.Parse(Console.ReadLine());

        if (pocet <= 0)
        {
            Console.WriteLine("Pocet musi byt vetsi nez 0!");
            return;
        }

        Console.Write("Zadej dolni mez (mensi cislo): ");
        int min = int.Parse(Console.ReadLine());

        Console.Write("Zadej horni mez (vetsi cislo): ");
        int max = int.Parse(Console.ReadLine());

        if (min >= max)
        {
            Console.WriteLine("Horni mez musi byt vetsi nez dolni mez!");
            return;
        }

        int[] cisla = new int[pocet];

        int kladna = 0, zaporna = 0, nulova = 0;
        int suda = 0, licha = 0;

        for (int i = 0; i < pocet; i++)
        {
            cisla[i] = rnd.Next(min, max + 1);
            Console.Write(cisla[i] + " ");

            if (cisla[i] > 0) kladna++;
            else if (cisla[i] < 0) zaporna++;
            else nulova++;

            if (cisla[i] % 2 == 0) suda++;
            else licha++;
        }

        Console.WriteLine("\n\nKladna cisla: " + kladna);
        Console.WriteLine("Zaporna cisla: " + zaporna);
        Console.WriteLine("Nulova cisla: " + nulova);
        Console.WriteLine("Suda cisla: " + suda);
        Console.WriteLine("Licha cisla: " + licha);

        int nalezeneMax = cisla[0];
        for (int i = 1; i < pocet; i++)
        {
            if (cisla[i] > nalezeneMax)
            {
                nalezeneMax = cisla[i];
            }
        }

        Console.WriteLine("\nNalezene maximum v poli: " + nalezeneMax);
        Console.WriteLine("=============================");

        if (nalezeneMax <= 0)
        {
            Console.WriteLine("Pro nekladny pocet nelze Fibonacciho posloupnost vygenerovat.");
        }
        else
        {
            int pocetClenu = nalezeneMax;
            if (pocetClenu > 93)
            {
                Console.WriteLine($"Pozor: Hodnota {nalezeneMax} je prilis vysoka, vypisu prvnich 93 clenu (limit typu ulong).");
                pocetClenu = 93;
            }

            Console.WriteLine($"Fibonacciho posloupnost (pocet prvku: {pocetClenu}):");

            ulong a = 0;
            ulong b = 1;
            ulong soucet = 0;

            for (int i = 0; i < pocetClenu; i++)
            {
                Console.Write(a);
                soucet += a;

                if (i < pocetClenu - 1)
                {
                    Console.Write(", ");
                }

                ulong dalsi = a + b;
                a = b;
                b = dalsi;
            }

            Console.WriteLine();
            Console.WriteLine($"Soucet zobrazenych clenu: {soucet}");
        }

        Console.WriteLine("=============================");
    }
}