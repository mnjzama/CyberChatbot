using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chatbot
{
    public class Task
    {
        // Properties to represent task details
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? ReminderDate { get; set; }
        public bool IsCompleted { get; set; }

        // Constructor to initialize a new task
        public Task(int id, string title, string description, DateTime? reminderDate = null)
        {
            Id = id;
            Title = title;
            Description = description;
            ReminderDate = reminderDate;
            IsCompleted = false;
        }

        // Override ToString method for better task representation
        public override string ToString()
        {
            string reminderText = ReminderDate.HasValue ? $"[Reminder: {ReminderDate.Value:dd/MM/yyyy}]" : "[No Reminder]";
            string statusText = IsCompleted ? "[Completed]" : "[Pending]";
            return $"Task ID: {Id}\nTask: {Title}\nDescription: {Description}\n{reminderText}\nStatus: {statusText}";
        }

        // Method to check if the reminder date is valid
        public bool IsValidReminderDate(DateTime? reminderDate)
        {
            if (reminderDate == null)
            {
                // Reminder is optional, so null is valid
                return true;
            }

            // If the reminder date is set, ensure it's today or later (no past dates)
            DateTime today = DateTime.Today;
            return reminderDate.Value.Date >= today;
        }
    }
}
