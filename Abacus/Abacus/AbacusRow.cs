using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using WinRT;

namespace Abacus
{
    public class AbacusRow : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? name = null) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private int _value = 0;
        public int Value {
            get => _value;
            set {
                if (_value != value) { 
                    _value = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _placeValue = 0;
        public int PlaceValue { 
            get => _placeValue;
            set {
                if (_placeValue != value) { 
                    _placeValue = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}
