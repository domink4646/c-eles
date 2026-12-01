using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11._03
{
    internal class Program
    {
        static void Main()
        {
            List<Versenyzok> rovid = File.ReadAllLines("rovidprogram.csv").Skip(1).Select(ln => new Versenyzok(ln)).ToList();
            List<Versenyzok> donto = File.ReadAllLines("donto.csv").Skip(1).Select(ln => new Versenyzok(ln)).ToList();

            Console.WriteLine($"Rövidprogramban levő versenyzők száma: {rovid.Count}");

            Console.WriteLine($"{(donto.Any(x => x.orszag == "HUN") ? "Van magyar versenyző a döntőben!" : "Nincs magyar versenyző a döntőben!")}");

            Console.WriteLine("Kérem a keresett versenyző nevét:");
            string keresettNev = Console.ReadLine();

            bool talalat = rovid.Any(x => x.nev == keresettNev);

            if(talalat)
            {
                var elsokor = rovid.Where(x => x.nev == keresettNev).Select(x => x.OsszPontszam).First();
                var dontokor = donto.Where(x => x.nev == keresettNev).Select(x => x.OsszPontszam).FirstOrDefault();
                if(dontokor != null)
                {
                    Console.WriteLine($"Versenyző összpontszám a döntőben: {dontokor + elsokor}" );
                }
                else
                {
                    Console.WriteLine($"Versenyző összpontszám a rövidprogramban: {elsokor}");
                }
            }
            else
            {
                Console.WriteLine("Ilyen nevű versenyző nem szerepel a rövidprogramban.");
            }


        }
    }
}
