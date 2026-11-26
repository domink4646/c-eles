using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11._26
{
    internal class Program
    {
        static void Main()
        {
            Feladat();
        }
        static void Feladat()
        {
            List<Allat> list1 = new List<Allat>()
            {
                new NovenyevoAllat("Zebra", "Equus quagga", 5, "fű"),
                new NovenyevoAllat("Elefánt", "Loxodonta africana", 10, "bogyó"),

                new HusevoAllat("Oroszlán", "Panthera leo", 8, "marhahús"),
                new HusevoAllat("Tigris", "Panthera tigris", 6, "csirkehús")
            };

            foreach (var i in list1)
            {
                i.kiirInformacio();
                if (i is NovenyevoAllat novenyevo)
                {
                    novenyevo.eszik();
                }
                else if (i is HusevoAllat husevo)
                {
                    husevo.eszik();
                }
            }
        }
    }
}
