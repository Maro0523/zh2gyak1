using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;

namespace Abacus
{
    public class DataModel : INotifyPropertyChanged
    {
        public ObservableCollection<AbacusRow> AbacusRow { get; } = new();

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null) { 
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private string _sumText = "";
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
        public RelayCommand AddRowCommand { get; }


        public DataModel()
        {
            AbacusRow.Add(new AbacusRow { Value = 0, PlaceValue = 1 });
            AbacusRow.Add(new AbacusRow { Value = 0, PlaceValue = 10 });

            AddRowCommand = new RelayCommand(() =>
            {
                int nextPlace = (int)System.Math.Pow(10, AbacusRow.Count);
                AbacusRow.Add(new AbacusRow { Value = 0, PlaceValue = nextPlace });
            });

            Calculate = new RelayCommand(async() => 
            { 
                SumText = "Számolás...";
                await Task.Delay(500);
                int osszeg = AbacusRow.Sum(r => r.Value * r.PlaceValue);
                SumText = $"{osszeg}";
            });
        }
    }
}
