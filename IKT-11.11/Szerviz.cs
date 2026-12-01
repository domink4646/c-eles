using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKT_11._11
{
    public class Szerviz
    {
        public int szervizId { get; private set; }
        public string rendszam { get; private set; }
        public string datum { get; private set; }
        public string muvelet { get; private set; }
        public int koltseg { get; private set; }
        public string szervizNev { get; private set; }

        public Szerviz(string line)
        {
            var parts = line.Split(';');
            szervizId = int.TryParse(parts[0], out int id) ? id : 0;
            rendszam = string.IsNullOrEmpty(parts[1]) ? "N/A" : parts[1];
            datum = string.IsNullOrEmpty(parts[2]) ? "N/A" : parts[2];
            muvelet = string.IsNullOrEmpty(parts[3]) ? "N/A" : parts[3];
            koltseg = int.TryParse(parts[4], out int cost) ? cost : 0;
            szervizNev = string.IsNullOrEmpty(parts[5]) ? "N/A" : parts[5];
        }

        public override string ToString()
        {
            return $"{szervizId}: {rendszam} - {datum}:{muvelet} ({koltseg}) {szervizNev}";
        }
    }
}
