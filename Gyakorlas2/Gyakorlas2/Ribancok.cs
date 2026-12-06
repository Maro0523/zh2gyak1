using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gyakorlas2
{
    public class Ribanc
    {
        public string Nev { get; set; } = "";
        public int Ertek { get; set; }

        public string Leiras => $"{Nev}, tarifája: {Ertek}";
    }
}
