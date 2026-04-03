using System;
using System.Collections.Generic;

namespace HomeworkModule09
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========== FACADE ==========\n");

            HomeTheaterFacade home = new HomeTheaterFacade();

            home.WatchMovie("Interstellar");
            Console.WriteLine();

            home.PlayGame("FIFA 25");
            Console.WriteLine();

            home.ListenMusic();
            Console.WriteLine();

            home.SetVolume(30);
            Console.WriteLine();

            home.TurnOffSystem();

            Console.WriteLine("\n========== COMPOSITE ==========\n");

            Directory root = new Directory("Root");
            Directory documents = new Directory("Documents");
            Directory images = new Directory("Images");

            File file1 = new File("file1.txt", 100);
            File file2 = new File("file2.txt", 200);
            File img1 = new File("photo.jpg", 500);

            documents.Add(file1);
            documents.Add(file2);
            images.Add(img1);

            root.Add(documents);
            root.Add(images);

            Console.WriteLine("---- File System Structure ----");
            root.Display();

            Console.WriteLine("\nTotal size: " + root.GetSize());
        }
    }


    class TV
    {
        public void On() => Console.WriteLine("TV ON");
        public void Off() => Console.WriteLine("TV OFF");
        public void SetChannel(string channel) => Console.WriteLine($"TV channel set to {channel}");
    }

    class AudioSystem
    {
        private int volume = 10;

        public void On() => Console.WriteLine("Audio ON");
        public void Off() => Console.WriteLine("Audio OFF");

        public void SetVolume(int v)
        {
            volume = v;
            Console.WriteLine($"Volume set to {volume}");
        }
    }

    class DVDPlayer
    {
        public void Play(string movie) => Console.WriteLine($"Playing movie: {movie}");
        public void Stop() => Console.WriteLine("DVD stopped");
    }

    class GameConsole
    {
        public void On() => Console.WriteLine("Console ON");
        public void PlayGame(string game) => Console.WriteLine($"Playing game: {game}");
    }

    class HomeTheaterFacade
    {
        private TV tv = new TV();
        private AudioSystem audio = new AudioSystem();
        private DVDPlayer dvd = new DVDPlayer();
        private GameConsole console = new GameConsole();

        public void WatchMovie(string movie)
        {
            Console.WriteLine("=== Watching Movie ===");
            tv.On();
            audio.On();
            audio.SetVolume(20);
            dvd.Play(movie);
        }

        public void PlayGame(string game)
        {
            Console.WriteLine("=== Playing Game ===");
            tv.On();
            console.On();
            console.PlayGame(game);
        }

        public void ListenMusic()
        {
            Console.WriteLine("=== Listening Music ===");
            tv.On();
            audio.On();
            audio.SetVolume(15);
        }

        public void SetVolume(int volume)
        {
            audio.SetVolume(volume);
        }

        public void TurnOffSystem()
        {
            Console.WriteLine("=== Turning Off System ===");
            dvd.Stop();
            audio.Off();
            tv.Off();
        }
    }


    abstract class FileSystemComponent
    {
        public string Name { get; set; }

        public FileSystemComponent(string name)
        {
            Name = name;
        }

        public abstract void Display(int depth = 0);
        public abstract int GetSize();
    }

    class File : FileSystemComponent
    {
        private int size;

        public File(string name, int size) : base(name)
        {
            this.size = size;
        }

        public override void Display(int depth = 0)
        {
            Console.WriteLine(new string('-', depth) + $" File: {Name} ({size} KB)");
        }

        public override int GetSize()
        {
            return size;
        }
    }

    class Directory : FileSystemComponent
    {
        private List<FileSystemComponent> children = new List<FileSystemComponent>();

        public Directory(string name) : base(name) { }

        public void Add(FileSystemComponent component)
        {
            if (!children.Contains(component))
            {
                children.Add(component);
            }
        }

        public void Remove(FileSystemComponent component)
        {
            if (children.Contains(component))
            {
                children.Remove(component);
            }
        }

        public override void Display(int depth = 0)
        {
            Console.WriteLine(new string('-', depth) + $" Directory: {Name}");

            foreach (var child in children)
            {
                child.Display(depth + 2);
            }
        }

        public override int GetSize()
        {
            int total = 0;
            foreach (var child in children)
            {
                total += child.GetSize();
            }
            return total;
        }
    }
}