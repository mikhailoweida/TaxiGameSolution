namespace TaxiGame.Core
{
    public class GameStartedEventArgs : EventArgs
    {
        public int PlayerCount { get; }

        public GameStartedEventArgs(int playerCount)
        {
            PlayerCount = playerCount;
        }
    }

    public class GameFinishedEventArgs : EventArgs
    {
        public string WinnerName { get; }

        public GameFinishedEventArgs(string winnerName)
        {
            WinnerName = winnerName;
        }
    }

    public class PlayerMovedEventArgs : EventArgs
    {
        public Player Player { get; }
        public int FromPosition { get; }
        public int ToPosition { get; }

        public PlayerMovedEventArgs(Player player, int from, int to)
        {
            Player = player;
            FromPosition = from;
            ToPosition = to;
        }
    }

    public class PlayerMoneyChangedEventArgs : EventArgs
    {
        public Player Player { get; }
        public int OldAmount { get; }
        public int NewAmount { get; }

        public PlayerMoneyChangedEventArgs(Player player, int oldAmount, int newAmount)
        {
            Player = player;
            OldAmount = oldAmount;
            NewAmount = newAmount;
        }
    }

    public class PlayerStatusChangedEventArgs : EventArgs
    {
        public Player Player { get; }
        public PlayerStatus OldStatus { get; }
        public PlayerStatus NewStatus { get; }

        public PlayerStatusChangedEventArgs(Player player, PlayerStatus oldStatus, PlayerStatus newStatus)
        {
            Player = player;
            OldStatus = oldStatus;
            NewStatus = newStatus;
        }
    }
}