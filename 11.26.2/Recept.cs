using System;
using System.Collections.Generic;
using System.Text;

namespace _11._26._2
{
    public class Recept
    {
        public string Nev { get; set; }
        public int hozzavalokSzama { get; set; }
        public int alapIdo { get; set; }

        public Recept(string nev, int hozzavalokSzama, int alapIdo)
        {
            this.Nev = nev;
            this.hozzavalokSzama = hozzavalokSzama;
            this.alapIdo = alapIdo;
        }

        public virtual void hozzavaloHozzad(int hozzavalo)
        {
            hozzavalokSzama += hozzavalo;
        }

        public virtual void idoNoveles(int perc)
        {
            alapIdo += perc;
        }

        public override string ToString()
        {
            return $"\nRecept: {Nev}\nHozzávalók: {hozzavalokSzama} db\nElkészítési idő: {alapIdo} perc";
        }
    }
}
