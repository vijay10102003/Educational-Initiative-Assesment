using System;

namespace DesignPatternDemo.Creational
{
    public abstract class Animal
    {
        public abstract void Speak();
    }

    public class Dog : Animal
    {
        public override void Speak() => Console.WriteLine("Dog says Woof");
    }

    public class Cat : Animal
    {
        public override void Speak() => Console.WriteLine("Cat says Meow");
    }

    public class AnimalFactory
    {
        public static Animal CreateAnimal(string type)
        {
            switch (type.ToLower())
            {
                case "dog": return new Dog();
                case "cat": return new Cat();
                default: throw new ArgumentException("Invalid animal type");
            }
        }
    }

    public class FactoryPatternDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Factory Pattern Demo ===");
            var dog = AnimalFactory.CreateAnimal("dog");
            var cat = AnimalFactory.CreateAnimal("cat");

            dog.Speak();
            cat.Speak();
            Console.WriteLine();
        }
    }
}
