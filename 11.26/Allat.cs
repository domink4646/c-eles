using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11._26
{
    public class Allat
    {
        public string Nev { get; private set;}
        public string Faj { get; private set;}
        public int Kor { get; private set; }

        public Allat(string nev, string faj, int kor)
        {
            Nev = nev;
            Faj = faj;
            Kor = kor;
        }

        public virtual void kiirInformacio()
        {
            Console.WriteLine($"\nNév: {Nev}\nFaj: {Faj}\nKor: {Kor}");
        }
    }
}
