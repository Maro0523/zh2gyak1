using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Gyakorlas3
{
    public class DataModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public ObservableCollection<Picsa> Picsak { get; } = new();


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

        private string _osszegSzoveg = "Összesen ennyiszer basztunk";
        public string OsszegSzoveg
        {
            get => _osszegSzoveg;
            set
            {
                if (_osszegSzoveg != value)
                {
                    _osszegSzoveg = value;
                    OnPropertyChanged();
                }
            }
        }

        private Picsa? _selectedPicsa = null;
        public Picsa? SelectedPicsa {
            get => _selectedPicsa;
            set {
                if (_selectedPicsa != value) {
                    _selectedPicsa = value;
                }
            }
        }

        public RelayCommand ResetCommand { get; }
        public RelayCommand Hozzaad { get; }
        public RelayCommand Szamol { get; }

        public DataModel() {
            ResetCommand = new RelayCommand(() => { Ertek = 0; Nev = "NaKit?"; });
            Hozzaad = new RelayCommand(() => {Picsak.Add(new Picsa{ Nev = this.Nev, Ertek = this.Ertek}); });
            Szamol = new RelayCommand(async () => {
                OsszegSzoveg = "Szamolas...";
                await Task.Delay(2000);
                int osszesen = Picsak.Sum(t => t.Ertek);
                int nagyokDarab = Picsak.Count(t => t.Ertek > 100);
                OsszegSzoveg = $"Összes baszás: {osszesen} | 100 feletti baszás: {nagyokDarab}";
            });
        }
    }

}
