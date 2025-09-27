using System;
using System.Collections.Generic;

namespace DesignPatternDemo.Behavioral
{
    public interface ICommand
    {
        void Execute();
    }

    public class Light
    {
        public void On() => Console.WriteLine("Light is ON");
        public void Off() => Console.WriteLine("Light is OFF");
    }

    public class LightOnCommand : ICommand
    {
        private readonly Light _light;
        public LightOnCommand(Light light) { _light = light; }
        public void Execute() => _light.On();
    }

    public class LightOffCommand : ICommand
    {
        private readonly Light _light;
        public LightOffCommand(Light light) { _light = light; }
        public void Execute() => _light.Off();
    }

    public class Invoker
    {
        private readonly List<ICommand> _commands = new List<ICommand>();
        public void StoreAndExecute(ICommand command)
        {
            _commands.Add(command);
            command.Execute();
        }
    }

    public class CommandPatternDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Command Pattern Demo ===");
            var light = new Light();
            var invoker = new Invoker();

            invoker.StoreAndExecute(new LightOnCommand(light));
            invoker.StoreAndExecute(new LightOffCommand(light));
            Console.WriteLine();
        }
    }
}
