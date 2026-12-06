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

namespace Gyakorlas1
{
    public class DataModel : INotifyPropertyChanged
    {
        public ObservableCollection<Tetel> Tetelek { get; } = new();
        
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

        private string _osszegSzamol = "A kurva anyád! ;)";
        public string OsszegSzamol { 
            get => _osszegSzamol;
            set {
                if (_osszegSzamol != value) {
                    _osszegSzamol = value;
                    OnPropertyChanged();
                }
            }
        }

        private Tetel? _selectedTetel = null;
        public Tetel? SelectedTetel
        {
            get => _selectedTetel;
            set {
                if (_selectedTetel != value) {
                    _selectedTetel = value;
                    OnPropertyChanged();
                }
            }
        }

        public RelayCommand Reset { get; }
        public RelayCommand HozzaadCommand { get; }

        public RelayCommand Szamol { get; }
        public DataModel()
        {
            Reset = new RelayCommand(() => { Ertek = 69; Name = "Még egyszer sem."; });
            HozzaadCommand = new RelayCommand(() => { Tetelek.Add(new Tetel { Name = this.Name, Ertek = this.Ertek }); });
            Szamol = new RelayCommand(async () =>
            {
                OsszegSzamol = "Szex...";
                await Task.Delay(2000);
                
                int osszes = Tetelek.Sum(t => t.Ertek);
                int osszesenNagyok = Tetelek.Count(t => t.Ertek > 40);
                OsszegSzamol = $"Összesen:{osszes} | Nagyok összesen: {osszesenNagyok}";
            });
        }
    }
}
