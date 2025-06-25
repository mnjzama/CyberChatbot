using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chatbot
{
    public class TaskManager
    { 
        private List<Task> tasks = new List<Task>(); // List to store tasks
        private int nextId = 1; // Variable to generate unique IDs for tasks

        // Method to add a new task
        public void AddTask(string title, string description, DateTime? reminderDate = null)
        {
            tasks.Add(new Task(nextId++, title, description, reminderDate));
        }

        // Method to get all tasks
        public List<Task> GetAllTasks()
        {
            return tasks;
        }

        // Method to get a task by its ID
        public Task GetTaskById(int id) =>
            tasks.FirstOrDefault(t => t.Id == id);

        // Method to update an existing task
        public bool UpdateTask(int id, string newTitle, string newDescription, DateTime? newReminder)
        {
            var task = GetTaskById(id);
            if (task != null)
            {
                if (!string.IsNullOrEmpty(newTitle)) task.Title = newTitle;
                if (!string.IsNullOrEmpty(newDescription)) task.Description = newDescription;
                if (newReminder.HasValue) task.ReminderDate = newReminder;
                return true;
            }
            return false;
        }

        // Method to mark a task as completed
        public bool CompleteTask(int id)
        {
            var task = GetTaskById(id);
            if (task != null)
            {
                task.IsCompleted = true;
                return true;
            }
            return false;
        }

        // Method to delete a task by its ID
        public bool DeleteTask(int id)
        {
            var task = GetTaskById(id);
            if (task != null)
            {
                tasks.Remove(task);
                return true;
            }
            return false;
        }

        // Method to get a formatted string of all tasks
        public string GetFormattedTaskList()
        {
            if (tasks.Count == 0)
            {
                return "📋 You currently have no tasks. Use option 1 to add a new task.";
            }

            string output = "🗒️  ----- Your Tasks -----\n\n";
            foreach (var task in tasks)
            {
                output += $"{task}\n────────────────────────\n";
            }
            output += $"Total Tasks: {tasks.Count}\n";
            return output;
        }
    }
}
