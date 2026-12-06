using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gyakorlas1
{
    public class Tetel
    {
        public string Name { get; set; } = "";
        public int Ertek { get; set; }

        public string Leiras => $"{Name}: {Ertek} Ft";
    }
}
