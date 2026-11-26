using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11._26
{
    public class HusevoAllat : Allat
    {
        public string kedvencHus { get; private set; }
        public HusevoAllat(string nev, string faj, int kor, string kedvencHus) : base(nev, faj, kor)
        {
            this.kedvencHus = kedvencHus;
        }

        public void eszik()
        {
            Console.WriteLine($"{Nev} eszik a kedvenc eledele a(z) {kedvencHus}.");
        }

        public override void kiirInformacio()
        {
            base.kiirInformacio();
            Console.WriteLine($"Kedvenc hús: {kedvencHus}");
        }
    }
}
