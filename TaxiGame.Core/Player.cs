using System.ComponentModel;

namespace TaxiGame.Core
{
    public class Player : INotifyPropertyChanged
    {
        private int _position;
        private int _money;
        private PlayerStatus _status = PlayerStatus.Active;

        public string Name { get; }
        public string Color { get; }

        public int Position
        {
            get => _position;
            set
            {
                if (_position != value)
                {
                    int oldPosition = _position;
                    _position = value;
                    OnPropertyChanged(nameof(Position));
                    PlayerMoved?.Invoke(this, new PlayerMovedEventArgs(this, oldPosition, value));
                }
            }
        }

        public int Money
        {
            get => _money;
            set
            {
                if (_money != value)
                {
                    int oldMoney = _money;
                    _money = value < 0 ? 0 : value;
                    OnPropertyChanged(nameof(Money));
                    PlayerMoneyChanged?.Invoke(this, new PlayerMoneyChangedEventArgs(this, oldMoney, value));

                    if (_money == 0)
                    {
                        Status = PlayerStatus.Bankrupt;
                    }
                }
            }
        }

        public PlayerStatus Status
        {
            get => _status;
            set
            {
                if (_status != value)
                {
                    _status = value;
                    OnPropertyChanged(nameof(Status));
                    OnPropertyChanged(nameof(IsActive));
                    PlayerStatusChanged?.Invoke(this, new PlayerStatusChangedEventArgs(this, _status, value));
                }
            }
        }

        public bool IsActive => Status == PlayerStatus.Active;

        public event EventHandler<PlayerMovedEventArgs>? PlayerMoved;
        public event EventHandler<PlayerMoneyChangedEventArgs>? PlayerMoneyChanged;
        public event EventHandler<PlayerStatusChangedEventArgs>? PlayerStatusChanged;
        public event PropertyChangedEventHandler? PropertyChanged;

        public Player(string name, string color, int startingMoney = 100)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Color = color ?? throw new ArgumentNullException(nameof(color));
            Money = startingMoney;
            Position = 0;
        }

        public void Move(int steps, int boardSize)
        {
            if (!IsActive) return;

            int newPosition = Math.Min(Position + steps, boardSize - 1);
            Position = newPosition;
        }

        public void SkipTurn() => Status = PlayerStatus.SkippingTurn;
        public void Activate() => Status = PlayerStatus.Active;

        public override string ToString()
        {
            return $"{Name} (Pos={Position}, Money={Money}, Status={Status})";
        }
       

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}