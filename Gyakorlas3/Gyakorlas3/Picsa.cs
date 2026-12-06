using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gyakorlas3
{
    public class Picsa
    {
        public string Nev { get; set; } = "";
        public int Ertek { get; set; }

        public string Leiras => $"{Nev}, ennyiszer basztam meg: {Ertek}";
    }
}
