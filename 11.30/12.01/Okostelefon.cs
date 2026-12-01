using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _12._01
{
    public class Okostelefon : Eszkoz
    {
        public double jelErosseg { get; set; }

        public Okostelefon(double jelerosseg, string nev, double suly, double teljtesitmeny) : base(nev, suly, teljtesitmeny)
        {
            this.jelErosseg = jelerosseg;
        }

        public override void SulyNovel(double suly)
        {
            base.SulyNovel(suly);
            if(suly > 0)
            {
                jelErosseg = suly / 0.1 * 2;
            }
        }

        public void JelErosit(double dbm)
        {
            jelErosseg += dbm;
        }

        public override string ToString()
        {
            return base.ToString() + $"Jelerősség: {jelErosseg} dBm";
        }
    }
}
