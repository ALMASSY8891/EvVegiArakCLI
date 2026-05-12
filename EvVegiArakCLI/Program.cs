using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvVegiArakCLI
{
    public class Program
    {
        static List<Arak> termekek = new List<Arak>();

        static void Main(string[] args)
        {
            // fájl beolvasása
            StreamReader sr = new StreamReader("TermekekArai.txt");
            sr.ReadLine();

            while (!sr.EndOfStream)
            {
                string sor = sr.ReadLine();

                if (!string.IsNullOrWhiteSpace(sor))
                {
                    termekek.Add(new Arak(sor));
                }
            }

            sr.Close();

          

            Console.WriteLine("1. feladat:");
            Console.WriteLine($"Az állományban {termekek.Count} db termék található.");

            Console.WriteLine();

            Console.WriteLine("4. feladat:");
            Console.Write("Kérem adja meg a termék kódját! ");
            int kod = int.Parse(Console.ReadLine());

            Arak keresett = termekek.FirstOrDefault(t => t.Kodszam == kod);

            if (keresett == null)
            {
                Console.WriteLine("Nincs ilyen termék a listában :(");
            }
            else
            {
                Console.WriteLine(
                    $"A(z) {keresett.Megnevezes} {HonapNev(keresett.MinHonapSorszam())} hónapban volt a legolcsóbb."
                );
            }

            Console.WriteLine();

            Console.WriteLine("5. feladat:");
            for (int honap = 9; honap <= 12; honap++)
            {
                int db = termekek.Count(t => t.MinHonapSorszam() == honap);
                Console.WriteLine($"A {honap} hónapban {db} db termék ára volt a legalacsonyabb.");
            }

            OlcsoFajlbaIras();

        }

        
        static void OlcsoFajlbaIras()
        {
            StreamWriter sw = new StreamWriter("Olcso.txt");

            foreach (Arak t in termekek)
            {
                sw.WriteLine($"{t.Kodszam};{t.Megnevezes};{t.MinHonapSorszam()}");
            }

            sw.Close();
        }
        static string HonapNev(int honap)
        {
            if (honap == 9) return "szeptember";
            if (honap == 10) return "október";
            if (honap == 11) return "november";
            return "december";
        }

    
    }
}

