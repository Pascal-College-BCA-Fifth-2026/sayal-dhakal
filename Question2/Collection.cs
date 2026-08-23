using System;
using System.Collections.Generic;

public class Collection
{
    public string[] GetAnimals()
    {
        return new string[] { "Lion", "Tiger", "Elephant", "Zebra" };
    }

    public List<(string Name, string Genre)> FetchSongs()
    {
        return new List<(string, string)>
        {
            ("Resham Firiri", "Folk"),
            ("Parelimaa", "Pop")
        };
    }

    public List<(string Name, string Genre, string Artist)> FetchSongs(bool includeArtist)
    {
        return new List<(string, string, string)>
        {
            ("Resham Firiri", "Folk", "Buddhi Pariyar"),
            ("Parelimaa", "Pop", "1974 AD")
        };
    }
}