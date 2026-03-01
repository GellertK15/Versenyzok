using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Versenyzok
{
    public class Adatok
    {
        public string Nev { get; set; }
        public DateTime SzuletesiDatum { get; set; }
        public string Nemzetiseg { get; set; }
        public int? Rajtszam { get; set; }

        public Adatok(string nev, DateTime szuletesiDatum, string nemzetiseg, int? rajtszam) 
        {
            Nev = nev;
            SzuletesiDatum = szuletesiDatum;
            Nemzetiseg = nemzetiseg;
            Rajtszam = rajtszam;
        }
    }
}
