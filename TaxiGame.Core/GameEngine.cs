// 1. Игрок не должен иметь возможность 2+ раза бросить кубик
// 2. Игрок не должен иметь возможность пропустить ход, не бросив кубик

using System.ComponentModel;
using System.Text.Json;

namespace TaxiGame.Core
{
    public class GameEngine : IGameEngine
    {
        private readonly Random _random = new();

        public GameState CurrentGame { get; private set; }
        public Player? CurrentPlayer => CurrentGame.CurrentPlayer;

        public event EventHandler<GameStartedEventArgs>? GameStarted;
        public event EventHandler<GameFinishedEventArgs>? GameFinished;
        public event EventHandler<PlayerMovedEventArgs>? PlayerMoved;
        public event EventHandler<PlayerMoneyChangedEventArgs>? PlayerMoneyChanged;
        public event PropertyChangedEventHandler? PropertyChanged;

        public GameEngine()
        {
            CurrentGame = new GameState();
            SubscribeToGameEvents();
        }

        private void SubscribeToGameEvents()
        {
            // Подписываемся на события всех игроков
            foreach (var player in CurrentGame.Players)
            {
                SubscribeToPlayerEvents(player);
            }

            // Подписываемся на добавление новых игроков
            CurrentGame.PropertyChanged += (sender, e) =>
            {
                if (e.PropertyName == nameof(GameState.Players) && CurrentGame.Players.Any())
                {
                    foreach (var player in CurrentGame.Players)
                    {
                        SubscribeToPlayerEvents(player);
                    }
                }
            };
        }

        private void SubscribeToPlayerEvents(Player player)
        {
            player.PlayerMoved += OnPlayerMoved;
            player.PlayerMoneyChanged += OnPlayerMoneyChanged;
            player.PlayerStatusChanged += OnPlayerStatusChanged;
        }

        private void OnPlayerMoved(object? sender, PlayerMovedEventArgs e)
        {
            PlayerMoved?.Invoke(this, e);
            OnPropertyChanged(nameof(CurrentGame));
        }

        private void OnPlayerMoneyChanged(object? sender, PlayerMoneyChangedEventArgs e)
        {
            PlayerMoneyChanged?.Invoke(this, e);
            OnPropertyChanged(nameof(CurrentGame));
        }

        private void OnPlayerStatusChanged(object? sender, PlayerStatusChangedEventArgs e)
        {
            OnPropertyChanged(nameof(CurrentGame));
        }

        public void StartNewGame(string[] playerNames)
        {
            if (playerNames.Length < 2 || playerNames.Length > 4)
                throw new ArgumentException("Players must be between 2 and 4");

            CurrentGame.InitializeNewGame(playerNames.ToList());

            // Переподписываемся на события новых игроков
            foreach (var player in CurrentGame.Players)
            {
                SubscribeToPlayerEvents(player);
            }

            GameStarted?.Invoke(this, new GameStartedEventArgs(playerNames.Length));
            OnPropertyChanged(nameof(CurrentGame));
        }

      
        public int RollDice()
        {
            if (!CurrentGame.IsGameActive)
                throw new InvalidOperationException("Game is not active");

            int result = _random.Next(1, 7);
            CurrentGame.LastDiceResult = result;

            var player = CurrentGame.CurrentPlayer!;
            int oldPos = player.Position;

            player.Move(result, CurrentGame.Board.Count);
            int newPos = player.Position;

            var cell = CurrentGame.Board[newPos];
            ApplyCellEffect(player, cell);

            if (newPos == CurrentGame.Board.Count - 1)
            {
                CurrentGame.IsGameActive = false;
                CurrentGame.GameStatus = $"{player.Name} wins!";
                GameFinished?.Invoke(this, new GameFinishedEventArgs(player.Name));
            }
            else
            {
                CurrentGame.GameStatus = $"{player.Name} moved from {oldPos} to {newPos}";

                MoveToNextPlayerAutomatically();
            }

           
            OnPropertyChanged(nameof(CurrentGame));

            return result;
        }

       
        private void MoveToNextPlayerAutomatically()
        {
            if (!CurrentGame.IsGameActive)
                return;

         
            var previousPlayer = CurrentGame.CurrentPlayer;

               do
              {
                CurrentGame.CurrentPlayerIndex =
                    (CurrentGame.CurrentPlayerIndex + 1) % CurrentGame.Players.Count;
                }
            
                 while (!CurrentGame.CurrentPlayer!.IsActive &&
                     CurrentGame.Players.Any(p => p.IsActive));

           
            if (previousPlayer?.Status == PlayerStatus.SkippingTurn)
            {
                previousPlayer.Activate();
            }

            CurrentGame.GameStatus = $"Turn: {CurrentGame.CurrentPlayer!.Name}";

           
        }
        

      /*  public void NextPlayer()
        {/*
            if (!CurrentGame.IsGameActive)
                return;

            do
            {
                CurrentGame.CurrentPlayerIndex =
                    (CurrentGame.CurrentPlayerIndex + 1) % CurrentGame.Players.Count;

            } while (!CurrentGame.CurrentPlayer!.IsActive &&
                     CurrentGame.Players.Any(p => p.IsActive));

            // Сбрасываем статус пропуска хода
            if (CurrentGame.CurrentPlayer?.Status == PlayerStatus.SkippingTurn)
            {
                CurrentGame.CurrentPlayer.Activate();
            }

            CurrentGame.GameStatus = $"Turn: {CurrentGame.CurrentPlayer!.Name}";
            OnPropertyChanged(nameof(CurrentGame));
            
        }*/
        
        private void ApplyCellEffect(Player player, BoardCell cell)
        {
            switch (cell.Type)
            {
                case CellType.Bonus:
                    player.Money += Math.Abs(cell.EffectValue);
                    break;

                case CellType.Penalty:
                    player.Money -= Math.Abs(cell.EffectValue);
                    break;

                case CellType.Taxi:
                    int move = cell.EffectValue > 0 ? 1 : -1;
                    player.Move(move, CurrentGame.Board.Count);
                    break;

                case CellType.CitySight:
                    player.Money += 5;
                    break;

                case CellType.Parking:
                    player.SkipTurn();
                    break;
            }

            if (player.Money < 0) player.Money = 0;
        }

        public void SaveGame(string filePath)
        {
            var json = JsonSerializer.Serialize(CurrentGame, new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            File.WriteAllText(filePath, json);
        }

        public void LoadGame(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Save file not found");

            string json = File.ReadAllText(filePath);
            var loadedGame = JsonSerializer.Deserialize<GameState>(json);

            if (loadedGame == null)
                throw new InvalidOperationException("Failed to load game");

            CurrentGame = loadedGame;

            // Переподписываемся на события игроков
            foreach (var player in CurrentGame.Players)
            {
                SubscribeToPlayerEvents(player);
            }

            OnPropertyChanged(nameof(CurrentGame));
        }

        public bool CanRollDice()
        {
            return CurrentGame.IsGameActive &&
                   CurrentPlayer != null &&
                   CurrentPlayer.IsActive;
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}