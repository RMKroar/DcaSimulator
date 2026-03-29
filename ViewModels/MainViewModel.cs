using DcaSimulator.Commands;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;

namespace DcaSimulator.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        // 1. Private Data Field
        private DateTime _inputStart = DateTime.Now.AddMonths(-1);
        private DateTime _inputEnd = DateTime.Now;
        private int _inputAmount;
        private int _inputInterval = 1;
        private string _txtResult = "-";

        // 2. Properties (Binding Targets)
        public DateTime InputStart { get => _inputStart; set { _inputStart = value; OnPropertyChanged(); Calculate(); } }
        public DateTime InputEnd { get => _inputEnd; set { _inputEnd = value; OnPropertyChanged(); Calculate(); } }
        public int InputAmount { get => _inputAmount; set { _inputAmount = value; OnPropertyChanged(); Calculate(); } }
        public int InputInterval { get => _inputInterval; set {
                int validatedValue = (value <= 0) ? 1 : value;
                if (_inputInterval == validatedValue) return;
                _inputInterval = validatedValue;
                OnPropertyChanged();
                Calculate();
        } }
        public string TxtResult { get => _txtResult; set { _txtResult = value; OnPropertyChanged(); } }

        // 3. Command Implementation
        // [CalculateCommand] is only required when binding to buttons
        public ICommand CalculateCommand => new RelayCommand(Calculate);

        private void Calculate()
        {
            if (InputInterval == 0) return;

            TimeSpan duration = InputEnd - InputStart;
            int days = duration.Days;

            int result = (days / InputInterval + 1) * InputAmount;
            TxtResult = $"{result}";
        }

        // 4. Connect with View (PropertyChanged)
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
