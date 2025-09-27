using AstronautSchedule.Models;
using AstronautSchedule.Observers;
using AstronautSchedule.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AstronautSchedule.Managers
{
    public sealed class ScheduleManager : ISubject
    {
        private static readonly Lazy<ScheduleManager> _instance = new Lazy<ScheduleManager>(() => new ScheduleManager());
        public static ScheduleManager Instance => _instance.Value;

        private readonly List<TaskItem> _tasks = new List<TaskItem>();
        private readonly List<IObserver> _observers = new List<IObserver>();

        private ScheduleManager() { }

        public void AddTask(TaskItem task)
        {
            if (task.EndTime <= task.StartTime)
            {
                Notify($"Error: Task \"{task.Name}\" has invalid start/end time.");
                Logger.Log($"Invalid task timing for {task.Name}");
                return;
            }

            var conflict = _tasks.FirstOrDefault(t => t.StartTime < task.EndTime && task.StartTime < t.EndTime);
            if (conflict != null)
            {
                Notify($"Error: Task conflicts with existing task \"{conflict.Name}\".");
                Logger.Log($"Conflict detected between {task.Name} and {conflict.Name}");
                return;
            }

            _tasks.Add(task);
            _tasks.Sort((a, b) => a.StartTime.CompareTo(b.StartTime));
            Notify($"Task \"{task.Name}\" added successfully.");
            Logger.Log($"Task added: {task.Name}");
        }

        public void RemoveTask(string taskName)
        {
            var task = _tasks.FirstOrDefault(t => t.Name.Equals(taskName, StringComparison.OrdinalIgnoreCase));
            if (task == null)
            {
                Notify("Error: Task not found.");
                Logger.Log($"Remove failed - Task not found: {taskName}");
                return;
            }
            _tasks.Remove(task);
            Notify($"Task \"{task.Name}\" removed successfully.");
            Logger.Log($"Task removed: {task.Name}");
        }

        public void ViewTasks()
        {
            if (_tasks.Count == 0)
            {
                Console.WriteLine("No tasks scheduled for the day.");
                return;
            }

            foreach (var task in _tasks)
                Console.WriteLine(task);
        }

        public void MarkTaskCompleted(string taskName)
        {
            var task = _tasks.FirstOrDefault(t => t.Name.Equals(taskName, StringComparison.OrdinalIgnoreCase));
            if (task == null)
            {
                Notify("Error: Task not found.");
                Logger.Log($"Completion failed - Task not found: {taskName}");
                return;
            }
            task.IsCompleted = true;
            Notify($"Task \"{task.Name}\" marked as completed.");
            Logger.Log($"Task completed: {task.Name}");
        }

        // Observer methods
        public void Attach(IObserver observer) => _observers.Add(observer);
        public void Detach(IObserver observer) => _observers.Remove(observer);
        public void Notify(string message)
        {
            foreach (var observer in _observers)
                observer.Update(message);
        }
    }
}
