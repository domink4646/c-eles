using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _12._01
{
    internal class Program
    {
        static void Main()
        {
            Feladat();
        }
        static void Feladat()
        {
            string laptopNev = Input<string>("Adja meg a laptop nevét! ");
            double laptopTomeg = Input<double>("Adja meg a laptop tömegét! ");
            double laptopTeljesitmeny = Input<double>("Adja meg a laptop teljesítményét! ");
            double laptopKapacitas = Input<double>("Adja meg a laptop kapacitását! ");

            string telefonNev = Input<string>("Adja meg a telefon nevét!");
            double telefonTomeg = Input<double>("Adja meg a telefon tömegét!");
            double telefonTeljesitmeny = Input<double>("Adja meg a telefon teljesítményét! ");
            double telefonJelerosseg = Input<double>("Adja meg a telefon jelerősségét!");

            double sulyvaltozas = Input<double>("Mennyivel változzon a súly?");
            double teljesitmenyvaltozas = Input<double>("Mennyivel változzon a teljesitmeny?");
            double jelerossegvaltozas = Input<double>("Mennyivel változzon a jelerosseg?");

            bool akkukimeles = Input<bool>("Szeretne e akkukimelőt?");

            Laptop laptop = new Laptop(laptopNev, laptopTomeg, laptopTeljesitmeny, laptopKapacitas);
            Okostelefon telefon = new Okostelefon(telefonJelerosseg, telefonNev, telefonTomeg, telefonTeljesitmeny);

            laptop.TeljtesitmenyNovel(teljesitmenyvaltozas);
            laptop.SulyNovel(sulyvaltozas);
            telefon.JelErosit(jelerossegvaltozas);
            telefon.TeljtesitmenyNovel(teljesitmenyvaltozas);
            telefon.SulyNovel(sulyvaltozas);

            if (akkukimeles)
            {
                laptop.AkkukimelesMod();
            }

            Console.WriteLine($"{laptop.ToString()}");
            Console.WriteLine($"{telefon.ToString()}");


        }
        static T Input<T>(string prompt)
        {
            Console.Write(prompt);
            return (T)Convert.ChangeType(Console.ReadLine(), typeof(T));
        }
    }
}
