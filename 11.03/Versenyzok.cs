using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11._03
{
    public class Versenyzok
    {
        public string nev { get; private set; }
        public string orszag { get; private set; }
        public double technikai { get; private set; }
        public double komponens { get; private set; }
        public int levonas { get; private set; }

        public Versenyzok(string sor)
        {
            string[] adatok = sor.Split(';');
            nev = adatok[0];
            orszag = adatok[1];
            technikai = double.Parse(adatok[2].Replace(',', '.'));
            komponens = double.Parse(adatok[3].Replace(',', '.'));
            levonas = int.Parse(adatok[4].Replace(',', '.'));
        }
    

        public double OsszPontszam => technikai + komponens - levonas;
    }
}
