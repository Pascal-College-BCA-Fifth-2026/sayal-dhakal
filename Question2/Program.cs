using System;

class Program
{
    static void Main()
    {
        Collection myColl = new Collection();

        Console.WriteLine("Animals: " + string.Join(", ", myColl.GetAnimals()));

        Console.WriteLine("\nSongs:");
        foreach (var song in myColl.FetchSongs())
            Console.WriteLine($"{song.Name} - {song.Genre}");

        Console.WriteLine("\nDetailed Songs:");
        foreach (var song in myColl.FetchSongs(true))
            Console.WriteLine($"{song.Name} | {song.Genre} | {song.Artist}");
    }
}