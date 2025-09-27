using System;

namespace AstronautSchedule.Models
{
    public class TaskItem
    {
        public string Name { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int Priority { get; set; }
        public bool IsCompleted { get; set; }

        public override string ToString()
        {
            string status = IsCompleted ? "[Completed]" : "";
            return $"{StartTime:HH:mm} - {EndTime:HH:mm}: {Name} [Priority {Priority}] {status}";
        }
    }
}
