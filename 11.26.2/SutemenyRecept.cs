using System;
using System.Collections.Generic;
using System.Text;

namespace _11._26._2
{
    public class SutemenyRecept : Recept
    {
        public int cukorMennyiseg { get; set; }
        public SutemenyRecept(string nev, int hozzavalokSzama, int alapIdo, int cukorMennyiseg) : base(nev, hozzavalokSzama, alapIdo)
        {
            this.cukorMennyiseg = cukorMennyiseg;
        }
        public override void hozzavaloHozzad(int hozzavalo)
        {
            base.hozzavaloHozzad(hozzavalo);
            cukorMennyiseg += 10;
        }
        public void dietasMod()
        {
            cukorMennyiseg /= 2;
        }
        
        public override string ToString()
        {
            base.ToString();
            return $"Cukor (g): {cukorMennyiseg}";
        }
    }
}
