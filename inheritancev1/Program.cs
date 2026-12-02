using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace inheritancev1
{
    internal class Program
    {
        static void Main()
        {
            Feladat();
        }
        static void Feladat()
        {
            #region 1. feladat

            string szuperhosNev1 = Input<string>("Szuperhős neve: ");
            double ero1 = Input<double>("Szuperhős ereje (kg): ");
            double energiaSzint1 = Input<double>("Szuperhős energia szintje (pont): ");
            double repulesiSebesseg = Input<double>("Szuperhős repülési sebessége (km/h): ");

            string szuperhosNev2 = Input<string>("\nSzuperhős neve: ");
            double ero2 = Input<double>("Szuperhős ereje (kg): ");
            double energiaSzint2 = Input<double>("Szuperhős energia szintje (pont): ");
            double mutaciosSzint = Input<double>("Szuperhős mutációs szintje (%): ");

            #endregion

            RepuloSzuperhos repuloSzuperhos = new RepuloSzuperhos(szuperhosNev1, ero1, energiaSzint1, repulesiSebesseg);
            MutansSzuperhos mutansSzuperhos = new MutansSzuperhos(szuperhosNev2, ero2, energiaSzint2, mutaciosSzint);

            #region 2. feladat

            double eroNovekedes = Input<double>("\nMennyivel növeljük az erőt (kg): ");
            double energiaNovekedes = Input<double>("Mennyivel növeljük az energia szintet (pont): ");
            double mutacioFokozas = Input<double>("Mennyivel növeljük a mutációs szintet (%): ");

            #endregion

            #region 3. feladat

            string pihenesValasz = Input<string>("Szeretnél pihenni? (igen/nem): ");

            #endregion

            Console.WriteLine("\nSzuperhősök adatai:");

            #region 4. feladat - Repuloszuperhos metodusai

            if (pihenesValasz.ToLower() == "igen")
            {
                repuloSzuperhos.Pihenes();
            }

            repuloSzuperhos.EroNovel(eroNovekedes);
            repuloSzuperhos.EnergiaNovel(energiaNovekedes);

            #endregion

            #region 4. feladat - Mutanszuperhos metodusai

            mutansSzuperhos.EroNovel(eroNovekedes);
            mutansSzuperhos.EnergiaNovel(energiaNovekedes);
            mutansSzuperhos.MutacioFokoz(mutacioFokozas);

            #endregion


            #region 5-6. feladat - Kiíratás, minta szerinti formában

            Console.WriteLine(repuloSzuperhos.ToString());
            Console.WriteLine(mutansSzuperhos.ToString());
            #endregion

        }
        static T Input<T>(string prompt)
        {
            Console.Write(prompt);
            return (T)Convert.ChangeType(Console.ReadLine(), typeof(T));
        }
    }
}
