using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11._26
{
    public class NovenyevoAllat : Allat
    {
        public string kedvencNoveny { get; private set; }
        public NovenyevoAllat(string nev, string faj, int kor, string kedvencNoveny) : base(nev, faj, kor)
        {
            this.kedvencNoveny = kedvencNoveny;
        }

        virtual public void eszik()
        {
            Console.WriteLine($"{Nev} szívesen eszik {kedvencNoveny}-t.");
        }

        public override void kiirInformacio()
        {
            base.kiirInformacio();
            Console.WriteLine($"Kedvenc növény: {kedvencNoveny}");
        }
    }
}
