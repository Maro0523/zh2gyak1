using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Gyakorlas1
{
    public class DataModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? name = null) { 
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private int _ertek = 50;
        public int Ertek {
            get => _ertek;
            set {
                if (_ertek != value) { 
                    _ertek = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Szoveg));
                }
            }
        }
        public string Szoveg => $"A csúszka értéke: {Ertek}";
    }
}
