using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Versenyzok
{
    internal class Programs
    {

        static void Main(string[] args)
        {
            Beolvasas beolvasas = new Beolvasas();
            List<Adatok> pilotak = beolvasas.Beolvas();

            Feladat3(pilotak);
            Feladat4(pilotak);
            Feladat5(pilotak);
            Feladat6(pilotak);
            Feladat7(pilotak);
        }

        static void Feladat3(List<Adatok> pilotak)
        {
            Console.WriteLine($"3. feladat: {pilotak.Count}");
        }

        static void Feladat4(List<Adatok> pilotak)
        {
            if (pilotak.Count > 0)
            {
                Console.WriteLine($"4. feladat: {pilotak.Last().Nev}");
            }
            else
            {
                Console.WriteLine("4. feladat: Nincs adat.");
            }
        }

        static void Feladat5(List<Adatok> pilotak)
        {
            Console.WriteLine($"5. feladat:");

            DateTime minimum = new DateTime(1901, 1, 1);

            var tizenkildencedikszazad = pilotak.Where(x => x.SzuletesiDatum < minimum);

            foreach (var p in tizenkildencedikszazad)
            {
                Console.WriteLine($"\t{p.Nev} ({p.SzuletesiDatum.ToString("yyyy. MM. dd.")})");
            }
        }

        static void Feladat6(List<Adatok> pilotak)
        {
            var legkisebbRajtszam = pilotak.Where(p => p.Rajtszam.HasValue).OrderBy(p => p.Rajtszam).First();
            Console.WriteLine($"6. feladat: {legkisebbRajtszam.Nemzetiseg}");
        }

        static void Feladat7(List<Adatok> pilotak)
        {
            var duplikalt = pilotak.Where(p => p.Rajtszam.HasValue)
                                   .GroupBy(p => p.Rajtszam)
                                   .Where(g => g.Count() > 1)
                                   .Select(g => g.Key);

            Console.WriteLine($"7. feladat: {string.Join(", ", duplikalt)}");
        }
    }
}
