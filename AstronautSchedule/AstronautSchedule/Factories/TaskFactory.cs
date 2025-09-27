using System;
using AstronautSchedule.Models;

namespace AstronautSchedule.Factories
{
    public static class TaskFactory
    {
        public static TaskItem CreateTask(string name, DateTime start, DateTime end, int priority)
        {
            return new TaskItem
            {
                Name = name,
                StartTime = start,
                EndTime = end,
                Priority = priority,
                IsCompleted = false
            };
        }
    }
}
