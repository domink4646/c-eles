using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11._26._2
{
    internal class Program
    {
        static void Main()
        {
            Feladat();
        }
        static void Feladat()
        {
            string sutemenyNev = Input<string>("Add meg a sütemény nevét: ");
            int hozzavalokSzama = Input<int>("Add meg a hozzávalók számát: ");
            int alapIdo = Input<int>("Add meg az elkészítési időt (perc): ");
            int cukorMennyiseg = Input<int>("Add meg a cukor mennyiségét (g): ");

            string levesNev = Input<string>("Add meg a leves nevét: ");
            int levesHozzavalokSzama = Input<int>("Add meg a leves hozzávalók számát: ");
            int levesAlapIdo = Input<int>("Add meg a leves elkészítési időt (perc): ");
            int vizMennyiseg = Input<int>("Add meg a víz mennyiségét (ml): ");

            Console.WriteLine();

            SutemenyRecept sutemeny = new SutemenyRecept(sutemenyNev, hozzavalokSzama, alapIdo, cukorMennyiseg);
            LevesRecept leves = new LevesRecept(levesNev, levesHozzavalokSzama, levesAlapIdo, vizMennyiseg);

            int pluszHozzavalo = Input<int>("Add meg hány hozzávalót szeretnél hozzáadni a süteményhez: ");
            int pluszIdo = Input<int>("Add meg hány percet szeretnél hozzáadni a leves elkészítési idejéhez: ");
            bool dietas = Input<bool>("Szeretnéd-e diétás módra állítani a süteményt? (true/false): ");
            bool vizNoveles = Input<bool>("Szeretnél-e vizet hozzáadni a leveshez? (true/false): ");
            if(vizNoveles)
            {
                int vizHozzaadas = Input<int>("Add meg hány ml vizet szeretnél hozzáadni a leveshez: ");
                leves.vizNoveles(vizHozzaadas);
            }

            sutemeny.hozzavaloHozzad(pluszHozzavalo);
            if (dietas)
                sutemeny.dietasMod();

            Console.WriteLine("--- Receptek adatai ---");
            Console.WriteLine($"{sutemenyNev} Hozzávalok: {sutemeny.hozzavalokSzama} db, Idő: {sutemeny.alapIdo} perc, {sutemeny.ToString()}");

            leves.idoNoveles(pluszIdo);

            Console.WriteLine($"{levesNev} Hozzávalok: {leves.hozzavalokSzama} db, Idő: {leves.alapIdo} perc, Víz: {leves.ToString()}");


        }
        static T Input<T>(string message)
        {
            Console.Write(message);
            return (T)Convert.ChangeType(Console.ReadLine(), typeof(T));
        }
    }
}
