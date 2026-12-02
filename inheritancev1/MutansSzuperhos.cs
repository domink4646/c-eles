using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inheritancev1
{
    public class MutansSzuperhos : Szuperhos
    {
        public double mutaciosSzint { get; set; }
        private double eroNovekedesMaradek;

        public MutansSzuperhos(string szuperHos, double Ero, double energiaSzint, double mutaciosSzint) : base(szuperHos, Ero, energiaSzint)
        {
            this.mutaciosSzint = mutaciosSzint;
        }

        public override void EroNovel(double kg)
        {
            base.EroNovel(kg);
            MutacioNovel(kg);
        }

        public void MutacioNovel(double novekedes)
        {
            if (novekedes <= 0)
            {
                return;
            }

            eroNovekedesMaradek += novekedes;
            int csokkenes = (int)(eroNovekedesMaradek / 50);

            if (csokkenes > 0)
            {
                mutaciosSzint -= csokkenes;
                eroNovekedesMaradek -= csokkenes * 50;
            }
        }

        public void MutacioFokoz(double fok)
        {
            this.mutaciosSzint += fok;
        }

        public override string ToString()
        {
            return base.ToString() + $", Mutációs szint: {mutaciosSzint}%";
        }
    }
}
