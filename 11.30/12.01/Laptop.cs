using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _12._01
{
    public class Laptop : Eszkoz
    {
        public double akkuKapacitas { get; set; }
        
        public Laptop(string nev, double suly, double teljtesitmeny, double akkukapacitas) : base(nev, suly, teljtesitmeny)
        {
            this.akkuKapacitas = akkukapacitas;
        }

        public override void TeljtesitmenyNovel(double teljtesitmeny)
        {
            base.Teljtesitmeny += teljtesitmeny;
            akkuKapacitas -= 200;
        }

        public void AkkukimelesMod()
        {
            akkuKapacitas *= 1.2;
        }

        public override string ToString()
        {
            return base.ToString() + $"{akkuKapacitas} mAh";
        }
        
    }
}
