using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _12._01
{
    public class Eszkoz
    {
        public string Nev { get; set; }
        public double Suly { get; set; }
        public double Teljtesitmeny { get; set; }

        public Eszkoz(string nev, double suly, double teljtesitmeny)
        {
            Nev = nev;
            Suly = suly;
            Teljtesitmeny = teljtesitmeny;
        }

        public virtual void SulyNovel(double suly)
        {
            Suly += suly;
        }

        public virtual void TeljtesitmenyNovel(double teljtesitmeny)
        {
            Teljtesitmeny += teljtesitmeny;
        }

        public override string ToString()
        {
            return $"Eszköz: {Nev}, Súly: {Suly} kg, Teljesítmény: {Teljtesitmeny} W";
        }
    }
}
