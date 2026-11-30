using System;
using System.Collections.Generic;
using System.Text;

namespace _11._26._2
{
    public class LevesRecept : Recept
    {
        public int vizMennyiseg { get; set; }

        public LevesRecept(string nev, int hozzavalokSzama, int alapIdo, int vizMennyiseg) : base(nev, hozzavalokSzama, alapIdo)
        {
            this.vizMennyiseg = vizMennyiseg;
        }

        public override void idoNoveles(int perc)
        {
            base.idoNoveles(perc);
            if (vizMennyiseg > 0)
                vizMennyiseg -= (perc / 5) * 10;
            else
                vizMennyiseg = 0;
        }

        public void vizNoveles(int ml)
        {
            vizMennyiseg += ml;
        }

        public override string ToString()
        {
            base.ToString();
            return $"Víz mennyisége (ml): {vizMennyiseg}";
        }

    }
}
