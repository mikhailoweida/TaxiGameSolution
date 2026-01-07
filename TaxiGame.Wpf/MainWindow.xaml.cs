using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TaxiGame.Core;

namespace TaxiGame.Wpf
{
    public partial class MainWindow : Window
    {
        private readonly GameEngine _engine;

        public MainWindow()
        {
            InitializeComponent();
            _engine = new GameEngine();

            // Подписываемся на события
            SubscribeToEvents();

            // Инициализируем UI
            InitializeUI();
        }

        private void SubscribeToEvents()
        {
            _engine.GameStarted += OnGameStarted;
            _engine.GameFinished += OnGameFinished;
            _engine.PlayerMoved += OnPlayerMoved;
            _engine.PropertyChanged += OnEnginePropertyChanged;
        }

        private void InitializeUI()
        {
            // Отключаем кнопки до начала игры
            UpdateButtonsState();

            // Обновляем последний результат кубика
            UpdateLastDice();
        }

        private void OnGameStarted(object? sender, GameStartedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                MessageBox.Show($"Игра началась с {e.PlayerCount} игроками!", "Новая игра",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                RefreshUI();
                UpdateButtonsState();
            });
        }

        private void OnGameFinished(object? sender, GameFinishedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                MessageBox.Show($"🎉 Поздравляем! {e.WinnerName} победил!", "Игра окончена",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                RefreshUI();
                UpdateButtonsState();
            });
        }

        private void OnPlayerMoved(object? sender, PlayerMovedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                RefreshUI();
                UpdateLastDice();
            });
        }

        private void OnEnginePropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(GameEngine.CurrentGame))
            {
                Dispatcher.Invoke(() =>
                {
                    RefreshUI();
                    UpdateLastDice();
                });
            }
        }

        // Валидация ввода чисел
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            // Проверяем, является ли ввод цифрой
            if (!char.IsDigit(e.Text, 0))
            {
                e.Handled = true;
                return;
            }

            // Проверяем, что итоговое число будет от 2 до 4
            var textBox = (TextBox)sender;
            var newText = textBox.Text.Insert(textBox.SelectionStart, e.Text);
            if (int.TryParse(newText, out int number))
            {
                if (number < 2 || number > 4)
                {
                    e.Handled = true;
                }
            }
        }

        // НАЧАТЬ НОВУЮ ИГРУ
        private void BtnStartNewGame_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(PlayerCountTextBox.Text, out int playerCount) ||
                playerCount < 2 || playerCount > 4)
            {
                MessageBox.Show("Введите количество игроков от 2 до 4", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Диалог ввода имен игроков
            var dialog = new PlayerNamesDialog(playerCount);
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _engine.StartNewGame(dialog.PlayerNames.ToArray());
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // БРОСИТЬ КУБИК
        private void BtnRoll_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int result = _engine.RollDice();

                // Показываем результат броска
                MessageBox.Show($"Игрок {_engine.CurrentPlayer?.Name} бросил кубик: {result}",
                    "Бросок кубика", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // СЛЕДУЮЩИЙ ИГРОК
        private void BtnNextPlayer_Click(object sender, RoutedEventArgs e)
        {
          //  _engine.NextPlayer();

            // Показываем чей ход
            if (_engine.CurrentPlayer != null)
            {
                MessageBox.Show($"Сейчас ходит: {_engine.CurrentPlayer.Name}",
                    "Смена хода", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // СОХРАНИТЬ ИГРУ
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!_engine.CurrentGame.IsGameActive)
            {
                MessageBox.Show("Нет активной игры для сохранения", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dlg = new SaveFileDialog
            {
                Filter = "Файлы игры Такси (*.taxi)|*.taxi|Все файлы (*.*)|*.*",
                DefaultExt = ".taxi",
                FileName = $"taxi_game_{DateTime.Now:yyyyMMdd_HHmmss}.taxi"
            };

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    _engine.SaveGame(dlg.FileName);
                    MessageBox.Show($"Игра сохранена в файл: {System.IO.Path.GetFileName(dlg.FileName)}",
                        "Сохранение успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // ЗАГРУЗИТЬ ИГРУ
        private void BtnLoad_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Файлы игры Такси (*.taxi)|*.taxi|Все файлы (*.*)|*.*",
                DefaultExt = ".taxi"
            };

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    _engine.LoadGame(dlg.FileName);
                    MessageBox.Show($"Игра загружена из файла: {System.IO.Path.GetFileName(dlg.FileName)}",
                        "Загрузка успешна", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем последний результат кубика
                    UpdateLastDice();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // ОБНОВЛЕНИЕ UI
        private void RefreshUI()
        {
            PlayersListView.ItemsSource = null;
            PlayersListView.ItemsSource = _engine.CurrentGame.Players;

            BoardItemsControl.ItemsSource = null;
            BoardItemsControl.ItemsSource = _engine.CurrentGame.Board;

            GameStatusTextBlock.Text = _engine.CurrentGame.GameStatus;

            // Обновляем состояние кнопок
            UpdateButtonsState();
        }

        private void UpdateButtonsState()
        {
            bool isGameActive = _engine.CurrentGame.IsGameActive;

            BtnRoll.IsEnabled = _engine.CanRollDice();
          //  BtnNextPlayer.IsEnabled = isGameActive;
            BtnSave.IsEnabled = isGameActive;
        }

        private void UpdateLastDice()
        {
            LastDiceTextBlock.Text = $"Последний кубик: {_engine.CurrentGame.LastDiceResult}";
        }

        protected override void OnClosed(EventArgs e)
        {
            // Отписываемся от событий
            if (_engine != null)
            {
                _engine.GameStarted -= OnGameStarted;
                _engine.GameFinished -= OnGameFinished;
                _engine.PlayerMoved -= OnPlayerMoved;
                _engine.PropertyChanged -= OnEnginePropertyChanged;
            }
            base.OnClosed(e);
        }
    }
}