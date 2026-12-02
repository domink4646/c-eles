using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inheritancev1
{
    public class RepuloSzuperhos : Szuperhos
    {
        public double repulesiSebesseg { get; set; }
        public RepuloSzuperhos(string szuperHos, double Ero, double energiaSzint, double repulesiSebesseg) : base(szuperHos, Ero, energiaSzint)
        {
            this.repulesiSebesseg = repulesiSebesseg;
        }
        public override void EroNovel(double kg)
        {
            base.EroNovel(kg);
            this.repulesiSebesseg -= 10;
        }

        public void Pihenes()
        {
            this.repulesiSebesseg *= 1.2;
        }
        public override string ToString()
        {
            return base.ToString() + $", Repülési sebesség: {repulesiSebesseg} km/h";
        }
    }
}
