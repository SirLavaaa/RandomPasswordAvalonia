using Avalonia;
using Avalonia.Input.Platform;
using Avalonia.Input;
using Avalonia.Controls.ApplicationLifetimes;
using RandomPasswordAvalonia.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia.Controls;
using RandomPasswordAvalonia.Views;

namespace RandomPasswordAvalonia.ViewModels
{
    public partial class MainWindowViewModel : INotifyPropertyChanged
    {
        private readonly PasswordGenerator _model = new();

        private int _length = 16;
        public int Length
        {
            get => _length;
            set
            {
                _length = value; OnPropertyChanged();
            }
        }

        private string _password = string.Empty;
        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); UpdateStrength();}
        }
       
        public bool UseUpper { get; set; } = true;
        public bool UseLower { get; set; } = true;
        public bool UseDigits { get; set; } = true;
        public bool UseSpecial { get; set; } = false;
         
        private string _strength = "";
        public string Strength
        {
            get => _strength;
            set { _strength = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> History { get; } = new();

        public ICommand GenerateCommand { get; }
        public ICommand CopyCommand { get; }

        public MainWindowViewModel()
        {
            GenerateCommand = new RelayCommand(Generete);
            CopyCommand = new RelayCommand(CopyToClipboard);
        }

        private void Generete()
        {
            Password = _model.Generate(Length, UseUpper, UseLower, UseDigits, UseSpecial);
            if (History.Count >= 5) History.RemoveAt(History.Count - 1);
            History.Insert(0, Password);
        }
        private async void CopyToClipboard()
        {
            var window = new Window();
            var clipboard = window.Clipboard;
            using var data = await clipboard.TryGetDataAsync();
            if (clipboard != null)
                await clipboard.SetTextAsync(Password);
        }

        private void UpdateStrength()
        {
            int score = 0;
            if (Password.Length >= 12) score++;
            if (Password.Any(char.IsUpper)) score++;
            if (Password.Any(char.IsDigit)) score++;
            if (Password.Any(c => "!@#$%^".Contains(c))) score++;
            Strength = score switch { >= 4 => "Сильный", >= 2 => "Средний", _ => "Слабый" };
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
