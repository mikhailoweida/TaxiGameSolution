using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace TaxiGame.Wpf
{
    /// <summary>
    /// Логика взаимодействия для PlayerNamesDialog.xaml
    /// </summary>
    public partial class PlayerNamesDialog : Window, INotifyPropertyChanged
    {
        private ObservableCollection<PlayerInput> _playerInputs = new();
        private string? _playerNamesContainer;

        public ObservableCollection<PlayerInput> PlayerInputs
        {
            get => _playerInputs;
            set
            {
                _playerInputs = value;
                OnPropertyChanged();
            }
        }

        public string? PlayerNamesContainer
        {
            get => _playerNamesContainer;
            set
            {
                _playerNamesContainer = value;
                OnPropertyChanged();
            }
        }

        public List<string> PlayerNames => PlayerInputs.Select(p => p.Name).ToList();

        public PlayerNamesDialog(int playerCount)
        {
            InitializeComponent();

            // Создаем поля для ввода имен
            for (int i = 1; i <= playerCount; i++)
            {
                PlayerInputs.Add(new PlayerInput(i, $"Игрок {i}"));
            }

            // Устанавливаем ItemsSource
            if (PlayerInputsContainer != null)
            {
                PlayerInputsContainer.ItemsSource = PlayerInputs;
            }
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем, что все имена заполнены
            if (PlayerInputs.Any(p => string.IsNullOrWhiteSpace(p.Name)))
            {
                MessageBox.Show("Пожалуйста, введите имена всех игроков", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class PlayerInput : INotifyPropertyChanged
    {
        private string _name = string.Empty;

        public int Number { get; }
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public PlayerInput(int number, string defaultName)
        {
            Number = number;
            Name = defaultName;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}