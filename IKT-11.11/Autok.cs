using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKT_11._11
{
    public class Autok
    {
        public string rendszam { get; private set; }
        public string marka { get; private set; }
        public string modell { get; private set; }
        public int gyartasiEv { get; private set; }
        public string uzemanyag { get; private set; }
        public int kilometerOra { get; private set; }

        public Autok(string line)
        {
            var parts = line.Split(';');
            rendszam = string.IsNullOrEmpty(parts[0]) ? "N/A" : parts[0];
            marka = string.IsNullOrEmpty(parts[1]) ? "N/A" : parts[1];
            modell = string.IsNullOrEmpty(parts[2]) ? "N/A" : parts[2];
            gyartasiEv = int.TryParse(parts[3], out int ev) ? ev : 0;
            uzemanyag = string.IsNullOrEmpty(parts[4]) ? "N/A" : parts[4];
            kilometerOra = int.TryParse(parts[5], out int km) ? km : 0;
        }

        public override string ToString()
        {
            return $"Rendszám: {rendszam}, {marka} - {modell} {gyartasiEv} évjárat ({uzemanyag}) {kilometerOra} km";
        }
    }
}
