using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chatbot
{
    public class TaskManager
    {
        private List<Task> tasks = new List<Task>();
        private int nextId = 1;

        public void AddTask(string title, string description, DateTime? reminderDate = null)
        {
            tasks.Add(new Task(nextId++, title, description, reminderDate));
        }

        public List<Task> GetAllTasks()
        {
            return tasks;
        }

        public Task GetTaskById(int id) =>
            tasks.FirstOrDefault(t => t.Id == id);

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

        public string GetFormattedTaskList()
        {
            if (tasks.Count == 0)
            {
                return "No tasks have been added yet.";
            }

            string output = "----- Your Tasks -----\n";
            foreach (var task in tasks)
            {
                output += $"{task}\n-----------------------\n";
            }
            return output;
        }
    }



}
