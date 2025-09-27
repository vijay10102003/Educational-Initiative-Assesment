using System;
using System.Collections.Generic;

namespace DesignPatternDemo.Behavioral
{
    public interface IObserver
    {
        void Update(string message);
    }

    public class ConcreteObserver : IObserver
    {
        private readonly string _name;
        public ConcreteObserver(string name) { _name = name; }
        public void Update(string message) => Console.WriteLine($"{_name} received: {message}");
    }

    public class Subject
    {
        private readonly List<IObserver> _observers = new List<IObserver>();
        public void Attach(IObserver observer) => _observers.Add(observer);
        public void Detach(IObserver observer) => _observers.Remove(observer);
        public void Notify(string message)
        {
            foreach (var obs in _observers)
                obs.Update(message);
        }
    }

    public class ObserverPatternDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Observer Pattern Demo ===");
            var subject = new Subject();
            var obs1 = new ConcreteObserver("Observer1");
            var obs2 = new ConcreteObserver("Observer2");

            subject.Attach(obs1);
            subject.Attach(obs2);

            subject.Notify("Event Occurred!");
            subject.Detach(obs1);
            subject.Notify("Another Event!");
            Console.WriteLine();
        }
    }
}
