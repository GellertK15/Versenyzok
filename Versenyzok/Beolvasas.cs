using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Versenyzok
{
    public class Beolvasas
    {
        public List<Adatok> Beolvas()
        {
            List<Adatok> adatok = new List<Adatok>();

            using (StreamReader sr = new StreamReader("pilotak.csv"))
            {
                sr.ReadLine();

                while (!sr.EndOfStream)
                {
                    string sor = sr.ReadLine();
                    string[] mezok = sor.Split(';');
                    string nev = mezok[0];
                    DateTime szuletesiDatum = DateTime.Parse(mezok[1]);
                    string nemzetiseg = mezok[2];
                    int? rajtszam = null;
                    if (!string.IsNullOrEmpty(mezok[3]))
                    {
                        rajtszam = int.Parse(mezok[3]);
                    }
                    Adatok adat = new Adatok(nev, szuletesiDatum, nemzetiseg, rajtszam);
                    adatok.Add(adat);
                }
            }
            return adatok;
        }
    }
}
