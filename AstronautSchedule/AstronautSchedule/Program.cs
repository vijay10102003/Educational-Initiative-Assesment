
using System;
using AstronautSchedule.Managers;
using AstronautSchedule.Factories;
using AstronautSchedule.Observers;
using AstronautSchedule.Utils;

namespace AstronautSchedule
{
    class Program
    {
        static void Main()
        {
            // Singleton instance of ScheduleManager
            var manager = ScheduleManager.Instance;
            var notifier = new ConsoleNotificationService();
            manager.Attach(notifier);

            while (true)
            {
                Console.WriteLine("\n=== Astronaut Schedule Manager ===");
                Console.WriteLine("1. Add Task");
                Console.WriteLine("2. Remove Task");
                Console.WriteLine("3. View Tasks");
                Console.WriteLine("4. Mark Task Completed");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Task Name: ");
                        string name = Console.ReadLine();

                        DateTime start = InputHelper.ReadDateTime("Start Time (yyyy-MM-dd HH:mm): ");
                        DateTime end = InputHelper.ReadDateTime("End Time (yyyy-MM-dd HH:mm): ");
                        int priority = InputHelper.ReadInt("Priority (1-5): ", 1, 5);

                        var task = Factories.TaskFactory.CreateTask(name, start, end, priority);
                        manager.AddTask(task);
                        break;

                    case "2":
                        Console.Write("Enter Task Name to Remove: ");
                        string removeName = Console.ReadLine();
                        manager.RemoveTask(removeName);
                        break;

                    case "3":
                        manager.ViewTasks();
                        break;

                    case "4":
                        Console.Write("Enter Task Name to Mark Completed: ");
                        string completeName = Console.ReadLine();
                        manager.MarkTaskCompleted(completeName);
                        break;

                    case "5":
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }
    }
}
