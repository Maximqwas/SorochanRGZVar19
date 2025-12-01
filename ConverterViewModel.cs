using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace SorochanRGZVar19
{
    public class ConverterViewModel : INotifyPropertyChanged
    {
        private string _inputValue = "";
        private double _resultValue;
        private UnitModel? _selectedInputUnit;
        private UnitModel? _selectedOutputUnit;
        public event PropertyChangedEventHandler? PropertyChanged;

        public ObservableCollection<UnitModel> Units { get; set; }

        public ConverterViewModel()
        {
            Units = new ObservableCollection<UnitModel>
            {
                new UnitModel { Name = "Метри (m)", Coefficient = 1.0 },
                new UnitModel { Name = "Кілометри (km)", Coefficient = 1000.0 },
                new UnitModel { Name = "Сантиметри (cm)", Coefficient = 0.01 },
                new UnitModel { Name = "Міліметри (mm)", Coefficient = 0.001 },
                new UnitModel { Name = "Милі (mi)", Coefficient = 1609.34 },
                new UnitModel { Name = "Ярди (yd)", Coefficient = 0.9144 },
                new UnitModel { Name = "Фути (ft)", Coefficient = 0.3048 },
                new UnitModel { Name = "Дюйми (in)", Coefficient = 0.0254 }
            };

            SelectedInputUnit = Units[0];
            SelectedOutputUnit = Units[1];
            //InputValue = 1;
        }

        public string  InputValue
        {
            get => _inputValue;
            set
            {
                if (_inputValue != value)
                {
                    _inputValue = value;
                    OnPropertyChanged();
                    Convert(); 
                }
            }
        }

        public UnitModel? SelectedInputUnit
        {
            get => _selectedInputUnit;
            set
            {
                if (_selectedInputUnit != value)
                {
                    _selectedInputUnit = value;
                    OnPropertyChanged();
                    Convert(); 
                }
            }
        }

        public UnitModel? SelectedOutputUnit
        {
            get => _selectedOutputUnit;
            set
            {
                if (_selectedOutputUnit != value)
                {
                    _selectedOutputUnit = value;
                    OnPropertyChanged();
                    Convert();
                }
            }
        }

        public double ResultValue
        {
            get => _resultValue;
            set
            {
                _resultValue = value;
                OnPropertyChanged();
            }
        }

        private void Convert()
        {
            if (SelectedInputUnit != null && SelectedOutputUnit != null)
            {
                if (double.TryParse(InputValue, out double val))
                {
                    double valueInMeters = val * SelectedInputUnit.Coefficient;
                    ResultValue = valueInMeters / SelectedOutputUnit.Coefficient;
                }
                else
                {
                    ResultValue = 0;
                }
            }
        }


        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}