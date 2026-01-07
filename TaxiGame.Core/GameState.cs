using System.ComponentModel;
using System.Text.Json.Serialization;

namespace TaxiGame.Core
{
    public class GameState : INotifyPropertyChanged
    {
        private string _gameStatus = "Game not started";
        private bool _isGameActive;

        public List<Player> Players { get; set; } = new();
        public List<BoardCell> Board { get; set; } = new();
        public int CurrentPlayerIndex { get; set; }
        public int LastDiceResult { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string GameStatus
        {
            get => _gameStatus;
            set
            {
                if (_gameStatus != value)
                {
                    _gameStatus = value;
                    OnPropertyChanged(nameof(GameStatus));
                }
            }
        }

        public bool IsGameActive
        {
            get => _isGameActive;
            set
            {
                if (_isGameActive != value)
                {
                    _isGameActive = value;
                    OnPropertyChanged(nameof(IsGameActive));
                }
            }
        }

        [JsonIgnore]
        public Player? CurrentPlayer => Players.Count > 0 ? Players[CurrentPlayerIndex] : null;

        public void InitializeNewGame(List<string> playerNames)
        {
            Players.Clear();
            var colors = new[] { "Blue", "Red", "Green", "Yellow" };

            for (int i = 0; i < playerNames.Count; i++)
                Players.Add(new Player(playerNames[i], colors[i]));

            InitializeBoard();

            CurrentPlayerIndex = 0;
            IsGameActive = true;
            GameStatus = $"{CurrentPlayer?.Name ?? "Unknown"} starts the game.";
        }

        private void InitializeBoard()
        {
            Board.Clear();
            var random = new Random();

            Board.Add(new BoardCell(0, CellType.Start, "Start"));

            for (int i = 1; i < 39; i++)
            {
                var type = GetRandomCellType(random);
                Board.Add(new BoardCell(
                    i,
                    type,
                    GetCellDescription(type),
                    random.Next(-10, 11)
                ));
            }

            Board.Add(new BoardCell(39, CellType.Finish, "Finish"));
        }

        private CellType GetRandomCellType(Random random)
        {
            var weights = new Dictionary<CellType, int>
            {
                [CellType.Normal] = 40,
                [CellType.Taxi] = 20,
                [CellType.Bonus] = 15,
                [CellType.Penalty] = 10,
                [CellType.CitySight] = 10,
                [CellType.Parking] = 5
            };

            int total = weights.Values.Sum();
            int roll = random.Next(total);
            int current = 0;

            foreach (var kv in weights)
            {
                current += kv.Value;
                if (roll < current)
                    return kv.Key;
            }

            return CellType.Normal;
        }

        private string GetCellDescription(CellType type)
        {
            return type switch
            {
                CellType.Start => "Start of the game",
                CellType.Normal => "Normal cell",
                CellType.Taxi => "Taxi ride",
                CellType.Bonus => "Bonus",
                CellType.Penalty => "Penalty",
                CellType.CitySight => "City Sight",
                CellType.Parking => "Parking zone",
                CellType.Finish => "Finish line",
                _ => "Unknown"
            };
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}