using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKT_11._11
{
    internal class Program
    {
        static void Main()
        {
            IKT();
        }
        static void IKT()
        {
            const string autokFile = "autok.csv";
            const string szervizFile = "szerviz.csv";

            List<Autok> autok = beolvas_Auto(autokFile);
            List<Szerviz> szervizek = beolvas_Szerviz(szervizFile);

            Console.WriteLine("Autók és szervízelések: ");

            Console.WriteLine("--------------------------------------------------");

            #region Adatok számának kiíratása

            Console.WriteLine($"A forrásban szereplő autók száma: {autok.Count}");
            Console.WriteLine($"A forrásban szereplő szervizelések száma: {szervizek.Count}");

            #endregion

            #region 1. feladat: Legnagyobb kilométeróra állású autó keresése a megadott üzemanyag típus alapján 

            Console.WriteLine("\n1. feladat: ");

            string kereses = Input<string>("Kérem adja meg a keresett üzemanyag típusát: \n")?.Trim() ?? "";

            Autok talalat = autok.Where(a => a.uzemanyag.Equals(kereses, StringComparison.OrdinalIgnoreCase)).OrderByDescending(a => a.kilometerOra).FirstOrDefault();

            Console.WriteLine(vanE(autok, kereses) ? $"\nA legnagyobb kilométeróra-állású, keresett üzemanyagú autó: {talalat}" : "\nNincs ilyen üzemanyagú autó.");

            #endregion

            #region 2. feladat: A megadott márkájú, legalacsonyabb kilométeróra-állású autó keresése

            string keresettMarka = Input<string>("\nKérem adja meg a keresett márkát: ")?.Trim() ?? "";
            Autok minimumAutok = autok.Where(a => a.marka.Equals(keresettMarka, StringComparison.OrdinalIgnoreCase)).OrderBy(a => a.kilometerOra).FirstOrDefault();

            Console.WriteLine("\n2. feladat: ");

            Console.WriteLine(minimumAutok != null ? $"A(z) {keresettMarka} márkájú, legalacsonyabb kilométeróra-állású autó: {minimumAutok}" : "Nincs ilyen márkájú autó.");

            #endregion

            #region 3. feladat: Keresett rendszámú autó megkeresése

            Console.WriteLine("\n3. feladat: ");

            string rendszam = Input<string>("\nKérem adja meg a keresett rendszámot (pl. ABC-123): \n")?.ToLower()?.Trim() ?? "";

            Autok keresett_Rendszam = autok.FirstOrDefault(a => a.rendszam.Equals(rendszam, StringComparison.OrdinalIgnoreCase));

            Console.WriteLine($"\nKeresett rendszámú autó: {(keresett_Rendszam != null ? keresett_Rendszam.ToString() : "Nincs ilyen autó.\n")}");

            #endregion

            #region 4. feladat:  2018 gyártási év alatti autók kilistázása ABC sorrendben a márka alapján

            Console.WriteLine("4. feladat: \n2018 gyártási év alatti autók kilistázása ABC sorrendben a márka alapján:\n");

            List<Autok> regiAutok = autok.Where(a => a.gyartasiEv < 2018).OrderBy(a => a.marka).ToList();
            Console.WriteLine(regiAutok.Count > 0 ? string.Join(Environment.NewLine, regiAutok.Select(a => a.ToString())) : "Nincs 2018 előtti autó a forrásban.");

            try
            {
                File.WriteAllLines("2018_elotti_autok.txt", regiAutok.Select(a => a.ToString()).ToArray());
                File.AppendAllLines("2018_elotti_autok.txt", new[] { $"\nA forrásban szereplő 2018 előtti autók száma: {regiAutok.Count}" });
                Console.WriteLine("\nA 2018 előtti autók listája a 2018_elotti_autok.txt fájlba került.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nHiba történt a jelentés fájlba írása közben: {ex.Message}");
            }

            #endregion

            #region 5. feladat: Átlagos kilóméteróra állás alatti autók száma

            long osszesKilometerOra = autok.Sum(a => (long)a.kilometerOra);
            double atlagosKilometerOra = autok.Count == 0 ? 0 : (double)osszesKilometerOra / autok.Count;

            int atlagAlattiAutokSzama = autok.Count(a => a.kilometerOra < atlagosKilometerOra);

            Console.WriteLine($"\n5. feladat: \nAz autók összes kilométeróra-állása: {osszesKilometerOra} km");
            Console.WriteLine($"Az autók átlagos kilométeróra-állása: {atlagosKilometerOra:F2} km");
            Console.WriteLine($"Átlag alatti kilométeróra-állású autók száma: {atlagAlattiAutokSzama}");

            #endregion

            #region 6. feladat: Statisztika készítése a szervízekről, 2026. május után a szerviz nevét és a hozzá tartozó szervízelések számát kiírva

            Console.WriteLine("\n6. feladat: \nStatisztika készítése a szervízekről, 2026. május után a szerviz nevét és a hozzá tartozó szervízelések számát kiírva:\n");

            Console.WriteLine(string.Join("\t\n", szervizek.Where(s => DateTime.TryParse(s.datum, out DateTime datum) && datum > new DateTime(2026, 5, 31)).GroupBy(s => s.szervizNev).Select(g => $"{g.Key}: {g.Count()} szervízelés")));

            #endregion

            #region 7. feladat: Autók és a hozzájuk tartozó szervizelések összekapcsolása

            Console.WriteLine("\n7. feladat: Autók és a hozzájuk tartozó szervizelések:");

            var autokSzervizelesekkel = autok.GroupJoin(szervizek, auto => auto.rendszam.Trim().ToUpperInvariant(), szerviz => szerviz.rendszam.Trim().ToUpperInvariant(), (auto, kapcsolodoSzervizek) => $"{auto} | Szervizelések: {kapcsolodoSzervizek.Count()}, összes költség: {kapcsolodoSzervizek.Sum(szerviz => (long)szerviz.koltseg):N0} Ft");

            string osszekapcsoltAdatok = string.Join(Environment.NewLine, autokSzervizelesekkel);
            Console.WriteLine(string.IsNullOrEmpty(osszekapcsoltAdatok) ? "Nincs összekapcsolható autó és szervizelés." : osszekapcsoltAdatok);

            #endregion

            Console.WriteLine("--------------------------------------------------");

        }
        static T Input<T>(string prompt)
        {
            Console.Write(prompt);
            return (T)Convert.ChangeType(Console.ReadLine()?.Trim(), typeof(T));
        }
        static List<Autok> beolvas_Auto(string file)
        {
            List<Autok> autok = new List<Autok>();
            try
            {
                autok = File.ReadAllLines(file).Skip(1).Select(line => new Autok(line)).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hiba történt a fájl beolvasása közben: {ex.Message}");
            }
            return autok;
        }
        static List<Szerviz> beolvas_Szerviz(string file)
        {
            List<Szerviz> szervizek = new List<Szerviz>();
            try
            {
                szervizek = File.ReadAllLines(file).Skip(1).Select(line => new Szerviz(line)).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hiba történt a fájl beolvasása közben: {ex.Message}");
            }
            return szervizek;
        }
        static bool vanE(List<Autok> autok, string kereses)
        {
            return autok.Any(a => a.uzemanyag.Equals(kereses, StringComparison.OrdinalIgnoreCase));
        }
    }
}
