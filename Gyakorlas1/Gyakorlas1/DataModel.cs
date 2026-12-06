using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

namespace Gyakorlas1
{
    public class DataModel : INotifyPropertyChanged
    {
        public ObservableCollection<Tetel> Tetelek { get; } = new();
        public RelayCommand HozzaadCommand { get; }
        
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
        public string Szoveg => $"A csúszka értéke: {Ertek} és ennyiszer basztam szét a női családtagjaid: {Name}";

        private string _name = "0";
        public string Name { 
            get => _name;
            set {
                if (_name != value) {
                    _name = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Szoveg));
                }
            }
        }

        public RelayCommand Reset { get; }
        public DataModel()
        {
            Reset = new RelayCommand(() => { Ertek = 69; Name = "Még egyszer sem."; });
            HozzaadCommand = new RelayCommand(() => { Tetelek.Add(new Tetel { Name = this.Name, Ertek = this.Ertek }); });
        }
    }
}
