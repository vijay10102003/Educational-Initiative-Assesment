using System;

namespace DesignPatternDemo.Structural
{
    public abstract class Coffee
    {
        public abstract double GetCost();
        public abstract string GetDescription();
    }

    public class SimpleCoffee : Coffee
    {
        public override double GetCost() => 5.0;
        public override string GetDescription() => "Simple Coffee";
    }

    public abstract class CoffeeDecorator : Coffee
    {
        protected readonly Coffee _coffee;
        public CoffeeDecorator(Coffee coffee) { _coffee = coffee; }
    }

    public class MilkDecorator : CoffeeDecorator
    {
        public MilkDecorator(Coffee coffee) : base(coffee) { }
        public override double GetCost() => _coffee.GetCost() + 1.5;
        public override string GetDescription() => _coffee.GetDescription() + ", Milk";
    }

    public class DecoratorPatternDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Decorator Pattern Demo ===");
            Coffee coffee = new SimpleCoffee();
            Console.WriteLine($"{coffee.GetDescription()} costs {coffee.GetCost()}");

            Coffee milkCoffee = new MilkDecorator(coffee);
            Console.WriteLine($"{milkCoffee.GetDescription()} costs {milkCoffee.GetCost()}");
            Console.WriteLine();
        }
    }
}
