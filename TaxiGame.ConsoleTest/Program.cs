using TaxiGame.Core;

namespace TaxiGame.ConsoleTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== TAXI BOARD GAME (Console Version) ===");
            Console.WriteLine("Welcome to the game!\n");

            var gameEngine = new GameEngine();
            bool exitRequested = false;

            while (!exitRequested)
            {
                DisplayMainMenu();
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        StartNewGame(gameEngine);
                        break;

                    case "2":
                        PlayGame(gameEngine);
                        break;

                    case "3":
                        SaveGame(gameEngine);
                        break;

                    case "4":
                        LoadGame(gameEngine);
                        break;

                    case "5":
                        DisplayGameInfo(gameEngine);
                        break;

                    case "6":
                        exitRequested = true;
                        Console.WriteLine("Goodbye! Thanks for playing.");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }

        // ---------------- MENU ----------------

        static void DisplayMainMenu()
        {
            Console.WriteLine("\n=== MAIN MENU ===");
            Console.WriteLine("1 - Start New Game");
            Console.WriteLine("2 - Continue Playing");
            Console.WriteLine("3 - Save Game");
            Console.WriteLine("4 - Load Game");
            Console.WriteLine("5 - Show Game Info");
            Console.WriteLine("6 - Exit");
            Console.Write("Choose an option: ");
        }

        // ---------------- NEW GAME ----------------

        static void StartNewGame(GameEngine gameEngine)
        {
            Console.Write("\nEnter number of players (2-4): ");

            if (int.TryParse(Console.ReadLine(), out int count) && count >= 2 && count <= 4)
            {
                var playerNames = new List<string>();

                for (int i = 0; i < count; i++)
                {
                    Console.Write($"Enter name for Player {i + 1}: ");
                    string name = Console.ReadLine() ?? $"Player {i + 1}";
                    playerNames.Add(name);
                }

                gameEngine.StartNewGame(playerNames.ToArray());

                Console.WriteLine("\nGame started!");
                DisplayPlayers(gameEngine);
                DisplayBoard(gameEngine);
            }
            else
            {
                Console.WriteLine("Invalid number of players.");
            }
        }

        // ---------------- GAME LOOP ----------------

        static void PlayGame(GameEngine gameEngine)
        {
            if (!gameEngine.CurrentGame.IsGameActive)
            {
                Console.WriteLine("Start or load a game first!");
                return;
            }

            bool continuePlaying = true;

            while (continuePlaying && gameEngine.CurrentGame.IsGameActive)
            {
                Console.WriteLine($"\n--- Turn: {gameEngine.CurrentGame.CurrentPlayer!.Name} ---");
                Console.WriteLine("1 - Roll Dice");
                Console.WriteLine("2 - Show Players");
                Console.WriteLine("3 - Show Board");
                Console.WriteLine("4 - Return to Main Menu");
                Console.Write("Choose: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        try
                        {
                            int result = gameEngine.RollDice();
                            Console.WriteLine($"Dice: {result}");

                            DisplayPlayers(gameEngine);

                         
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;

                    case "2":
                        DisplayPlayers(gameEngine);
                        break;

                    case "3":
                        DisplayBoard(gameEngine);
                        break;

                    case "4":
                        continuePlaying = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        // ---------------- SAVE GAME ----------------

        static void SaveGame(GameEngine gameEngine)
        {
            if (!gameEngine.CurrentGame.IsGameActive)
            {
                Console.WriteLine("No active game to save.");
                return;
            }

            Console.Write("Enter save file name (without extension): ");
            string fileName = Console.ReadLine()??"";

            if (!string.IsNullOrWhiteSpace(fileName))
            {
                string finalName = $"{fileName}.taxi";
                gameEngine.SaveGame(finalName);

                Console.WriteLine($"Game saved to file: {finalName}");
            }
        }

        // ---------------- LOAD GAME ----------------

        static void LoadGame(GameEngine gameEngine)
        {
            Console.Write("Enter file name to load (without extension): ");
            string fileName = Console.ReadLine()??"";

            if (!string.IsNullOrWhiteSpace(fileName))
            {
                string finalName = $"{fileName}.taxi";

                try
                {
                    gameEngine.LoadGame(finalName);

                    Console.WriteLine("Game loaded!");
                    DisplayPlayers(gameEngine);
                    DisplayBoard(gameEngine);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Could not load game: {ex.Message}");
                }
            }
        }

        // ---------------- GAME INFO ----------------

        static void DisplayGameInfo(GameEngine gameEngine)
        {
            var game = gameEngine.CurrentGame;
            Console.WriteLine("\n=== GAME STATUS ===");
            Console.WriteLine($"Status: {game.GameStatus}");
            Console.WriteLine($"Current Player: {game.CurrentPlayer?.Name}");
            Console.WriteLine($"Last Dice Roll: {game.LastDiceResult}");
            Console.WriteLine($"Active: {(game.IsGameActive ? "Yes" : "No")}");
        }

        // ---------------- DISPLAY HELPERS ----------------

        static void DisplayPlayers(GameEngine gameEngine)
        {
            var game = gameEngine.CurrentGame;

            Console.WriteLine("\n=== PLAYERS ===");

            foreach (var p in game.Players)
            {
                string current = p == game.CurrentPlayer ? " ← CURRENT" : "";
                Console.WriteLine($"{p}{current}");
            }
        }

        static void DisplayBoard(GameEngine gameEngine)
        {
            var game = gameEngine.CurrentGame;

            Console.WriteLine("\n=== BOARD ===");

            foreach (var cell in game.Board)
            {
                var playersHere = game.Players
                    .Where(p => p.Position == cell.Position)
                    .Select(p => p.Name);

                string playersText = playersHere.Any()
                    ? $" [Players: {string.Join(", ", playersHere)}]"
                    : "";

                Console.WriteLine($"{cell}{playersText}");
            }
        }
    }
}
