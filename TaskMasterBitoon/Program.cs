using System;

namespace TaskMaster
{
    // Value type (stored on the stack when used locally)
    struct TaskPriority
    {
        public int Level;

        public TaskPriority(int level)
        {
            Level = level;
        }
    }

    // Reference type (stored on the heap)
    class UserTask
    {
        public string Title { get; set; }
        public TaskPriority Priority { get; set; }

        public UserTask(string title, TaskPriority priority)
        {
            Title = title;
            Priority = priority;
        }

        public void DisplayTask()
        {
            Console.WriteLine($"Task: {Title}");
            Console.WriteLine($"Priority Level: {Priority.Level}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // camelCase local variables
            TaskPriority taskPriority = new TaskPriority(1);
            UserTask userTask = new UserTask("Finish Programming Assignment", taskPriority);

            userTask.DisplayTask();

            Console.ReadLine();
        }
    }
}