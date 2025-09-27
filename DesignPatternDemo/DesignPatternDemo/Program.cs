using System;
using DesignPatternDemo.Behavioral;
using DesignPatternDemo.Creational;
using DesignPatternDemo.Structural;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Design Pattern Demonstration ===\n");

        // Behavioral Patterns
        ObserverPatternDemo.Run();
        CommandPatternDemo.Run();

        // Creational Patterns
        SingletonPatternDemo.Run();
        FactoryPatternDemo.Run();

        // Structural Patterns
        AdapterPatternDemo.Run();
        DecoratorPatternDemo.Run();

        Console.WriteLine("\n=== End of Demo ===");
    }
}
