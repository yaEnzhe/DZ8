using System;

namespace Tumakov8.Classes
{
    public class Song
    {
        string name; //название песни
        string author; //автор песни
        Song prev; //связь с предыдущей песней в списке
        public Song(string name, string author, Song prev)
        {
            this.name = name;
            this.author = author;
            this.prev = prev;
        }

        public Song(string name, string author)
        {
            this.name = name;
            this.author = author;
            prev = null;
        }

        public Song()
        {}

        /// <summary> Метод для печати названия песни и ее исполнителя </summary>
        public static void PrintInfo(Song song)
        {
            Console.WriteLine($"\n'{song.name}' - {song.author}");

        }

        /// <summary> Метод, который сравнивает между собой два объекта-песни: </summary>
        public static void Equals(Song song1, Song song2)
        {
            if (song1.author == song2.author)
            {
                Console.WriteLine($"У этих песен один автор: {song1.author}");
            }
            else
            {
                Console.WriteLine("У песен разные авторы");
            }
            if (song1.name == song2.name)
            {
                Console.WriteLine($"У этих песен одно название: {song1.name}");
            }
            else
            {
                Console.WriteLine($"У этих песен разные названия \nПервая песня '{song1.name}' \nВторая песня '{song2.name}'");
            }
        }
    }
}