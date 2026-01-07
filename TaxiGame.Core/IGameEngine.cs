using System.ComponentModel;

namespace TaxiGame.Core
{
    public interface IGameEngine : INotifyPropertyChanged
    {
        GameState CurrentGame { get; }
        Player? CurrentPlayer { get; }

        event EventHandler<GameStartedEventArgs>? GameStarted;
        event EventHandler<GameFinishedEventArgs>? GameFinished;
        event EventHandler<PlayerMovedEventArgs>? PlayerMoved;
        event EventHandler<PlayerMoneyChangedEventArgs>? PlayerMoneyChanged;

        void StartNewGame(string[] playerNames);
        int RollDice();
        //void NextPlayer();
        void SaveGame(string filePath);
        void LoadGame(string filePath);

        bool CanRollDice();
    }
}