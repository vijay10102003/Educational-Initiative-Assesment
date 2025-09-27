using System;

namespace DesignPatternDemo.Structural
{
    public class EuropeanPlug
    {
        public void Connect() => Console.WriteLine("Connected using European plug");
    }

    public interface IUSPlug
    {
        void ConnectUS();
    }

    public class PlugAdapter : IUSPlug
    {
        private readonly EuropeanPlug _plug;
        public PlugAdapter(EuropeanPlug plug) { _plug = plug; }
        public void ConnectUS() => _plug.Connect();
    }

    public class AdapterPatternDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Adapter Pattern Demo ===");
            EuropeanPlug euPlug = new EuropeanPlug();
            IUSPlug adapter = new PlugAdapter(euPlug);
            adapter.ConnectUS();
            Console.WriteLine();
        }
    }
}
