using System;
using static System.Net.Mime.MediaTypeNames;

namespace VideoGameObjectList
{
    class VideoGame
    {
        public string _Title;
        public string _Developer;
        public string _Genre;
        public int _ReleaseYear;

        public VideoGame(string title, string developer, string genre, int releaseYear)
        {
            _Title = title;
            _Developer = developer;
            _Genre = genre;
            _ReleaseYear = releaseYear;
        }

        public void DisplayGame()
        {
            Console.WriteLine($"{_Title} ({_ReleaseYear}) - {_Genre} - Developed by {_Developer}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<VideoGame> games = new Queue<VideoGame>();
            games.Enqueue(new VideoGame("Elden Ring", "FromSoftware", "Action RPG", 2022));
            games.Enqueue(new VideoGame("MechWarrior 5: Mercenaries", "Pirahna Games", "Tactical Mech Shooter", 2021));
            games.Enqueue(new VideoGame("Halo: Combat Evolved", "Bungie", "First Person Shooter", 2001));
            games.Enqueue(new VideoGame("XCOM: UFO Defense", "Mythos Games", "Turn-Based Tactics", 1995));
            games.Enqueue(new VideoGame("Undertale", "Toby Fox (Solo Published/Developed)", "Indie RPG", 2015));

            VideoGame[] gamesArray = games.ToArray();

            for (int i = 0; i < gamesArray.Length; i++)
            {
                if (gamesArray[i]._Title == "Undertale")
                {
                    Console.WriteLine($"Undertale found at index {i}.");
                    break;
                }
            }

            
            Console.WriteLine($"\nNumber of games in the queue: {games.Count}\n");

            
            Console.WriteLine("All games in the queue:");
            foreach (VideoGame game in games)
            {
                game.DisplayGame();
            }

            Console.WriteLine("\nRemoving first game in queue...");
            VideoGame removedGame = games.Dequeue();
            Console.Write("Game Removed:");
            removedGame.DisplayGame();

            Console.WriteLine("All games in the queue:");
            foreach (VideoGame game in games)
            {
                game.DisplayGame();
            }

        }
    }
}