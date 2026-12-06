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

namespace Gyakorlas2
{
    public class DataModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public ObservableCollection<Ribanc> Ribancok { get; } = new();

        private void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private int _ertek = 10;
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
        public string Szoveg => $"A csiscska {Ertek}-et húzott: {Nev}x.";

        private string _nev = "Hányszor?";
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

        private string _osszegSzoveg = "Buzi vagy!";
        public string OsszegSzoveg { 
            get => _osszegSzoveg;
            set {
                if (_osszegSzoveg != value) { 
                    _osszegSzoveg= value;
                    OnPropertyChanged();
                }
            }
        }

        private Ribanc? _selectedRibanc = null;
        public Ribanc? SelectedRibanc {
            get => _selectedRibanc;
            set {
                if (_selectedRibanc != value) {
                    _selectedRibanc = value;
                    OnPropertyChanged();
                }
            }
        }

        public RelayCommand ResetCommand { get; }
        public RelayCommand Hozzaad { get; }

        public RelayCommand Szamol { get; }

        public DataModel() {
            ResetCommand = new RelayCommand(() => { Ertek = 69; Nev = "NOS?"; });
            Hozzaad = new RelayCommand(() => { Ribancok.Add(new Ribanc{ Nev = this.Nev, Ertek = this.Ertek }); });
            Szamol = new RelayCommand(async () =>
            {
                OsszegSzoveg = "Számolóm geci...";
                await Task.Delay(1000);
                int osszesen = Ribancok.Sum(r => r.Ertek);
                int nagyokDb = Ribancok.Count(r => r.Ertek > 50);
                OsszegSzoveg = $"Összes punci: {osszesen} | idős punik: {nagyokDb}";
            });
        }

    }
}
