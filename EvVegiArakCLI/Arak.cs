using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvVegiArakCLI
{
    public class Arak
    {
        public int Kodszam { get; }
        public string Megnevezes { get; }
        public int Szeptember { get; }
        public int Oktober { get; }
        public int November { get; }
        public int December { get; }

        public Arak(string sor)
        {
            string[] adatok = sor.Split(';');

            Kodszam = int.Parse(adatok[0]);
            Megnevezes = adatok[1].Split(',')[0];

            Szeptember = int.Parse(adatok[2]);
            Oktober = int.Parse(adatok[3]);
            November = int.Parse(adatok[4]);
            December = int.Parse(adatok[5]);
        }

        public int MinHonapSorszam()
        {
            int min = Math.Min(
                Math.Min(Szeptember, Oktober),
                Math.Min(November, December)
            );

            if (Szeptember == min) return 9;
            if (Oktober == min) return 10;
            if (November == min) return 11;
            return 12;
        }
    }
}




