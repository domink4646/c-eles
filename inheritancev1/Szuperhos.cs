using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inheritancev1
{
    public class Szuperhos
    {
        public string szuperHos { get; set; }
        public double Ero { get; set; }
        public double energiaSzint { get; set; }

        public Szuperhos(string szuperHos, double Ero, double energiaSzint)
        {
            this.szuperHos = szuperHos;
            this.Ero = Ero;
            this.energiaSzint = energiaSzint;
        }

        public virtual void EroNovel(double kg)
        {
            this.Ero += kg;
        }

        public virtual void EnergiaNovel(double energia)
        {
            this.energiaSzint += energia;
        }

        public override string ToString()
        {
            return $"Szuperhős neve: {szuperHos}, Ereje: {Ero} kg, Energia szint: {energiaSzint} pont";
        }

    }
}
