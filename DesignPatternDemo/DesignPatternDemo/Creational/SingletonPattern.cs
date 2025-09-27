using System;

namespace DesignPatternDemo.Creational
{
    public sealed class Singleton
    {
        private static readonly Lazy<Singleton> _instance = new Lazy<Singleton>(() => new Singleton());
        public static Singleton Instance => _instance.Value;
        private Singleton() { }

        public void ShowMessage() => Console.WriteLine("Singleton Instance Active!");
    }

    public class SingletonPatternDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Singleton Pattern Demo ===");
            Singleton.Instance.ShowMessage();
            Console.WriteLine();
        }
    }
}
