using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Abacus2
{
    public class DataModel : INotifyPropertyChanged
    {
        public ObservableCollection<AbacusRow> AbacusRows { get; } = new();

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? name = null) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private string _sumText = "Egyelőre semmi.";
        public string SumText { 
            get => _sumText;
            set {
                if (_sumText != value) { 
                    _sumText = value;
                    OnPropertyChanged();
                }
            }
        }

        public RelayCommand Calculate { get; }
        public RelayCommand AddAbacusRow { get; }

        public DataModel()
        {
            AbacusRows.Add(new AbacusRow { Value = 0, PlaceValue = 1 });
            AbacusRows.Add(new AbacusRow { Value = 0, PlaceValue = 10 });

            AddAbacusRow = new RelayCommand(() => {
                int nextPlace = (int)System.Math.Pow(10, AbacusRows.Count);
                AbacusRows.Add(new AbacusRow { Value = 0, PlaceValue = nextPlace });
            });

            Calculate = new RelayCommand(async () =>
            {
                SumText = "Számolás...";
                await Task.Delay(2000);
                int osszeg = AbacusRows.Sum(a => a.Value * a.PlaceValue);
                SumText = $"{osszeg}";
            });
        }
    }
}
