using System;

namespace AstronautSchedule.Observers
{
    public class ConsoleNotificationService : IObserver
    {
        public void Update(string message)
        {
            Console.WriteLine(message);
        }
    }
}
