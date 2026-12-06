using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

namespace Gyakorlas3
{
    public class DataModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public ObservableCollection<Picsa> Picsak { get; } = new();
        public RelayCommand Hozzaad { get; }


        private void OnPropertyChanged([CallerMemberName] string? name = null) { 
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private int _ertek = 69;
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

        public string Szoveg => $"Anyádat ennyiszer basztam meg:{Ertek}, plusz a {Nev} is.";

        public string _nev = "Hugod";
        public string Nev { 
            get => _nev;
            set {
                if (_nev != value) {
                    _nev = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Szoveg));
                }
            }
        }

        public RelayCommand ResetCommand { get; }

        public DataModel() {
            ResetCommand = new RelayCommand(() => { Ertek = 0; Nev = "NaKit?"; });
            Hozzaad = new RelayCommand(() => {Picsak.Add(new Picsa{ Nev = this.Nev, Ertek = this.Ertek}); });
        }
    }

}
