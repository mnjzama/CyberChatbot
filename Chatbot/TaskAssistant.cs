using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Chatbot
{
    public class TaskAssistant
    {
        private TaskManager taskManager;
        private MainWindow mainWindow;
        private ActivityLog activityLog;
        public bool ExitRequested { get; private set; } = false;

        private Action<string> outputCallback;

        private bool expectingUpdateId = false;
        private bool updatingTask = false;
        private int taskIdToUpdate = -1;

        private bool expectingTitle = false;
        private bool expectingDescription = false;
        private bool expectingReminder = false;

        private bool expectingCompleteId = false;
        private bool expectingDeleteId = false;

        private string tempTitle;
        private string tempDescription;
        private DateTime? reminderDate = null;

        private TaskWindow taskWindow;

        // Constructor that initializes the task assistant with necessary components
        public TaskAssistant(TaskManager taskManager, MainWindow mainWindow, TaskWindow taskWindow)
        {
            this.taskManager = taskManager;
            this.mainWindow = mainWindow;
            this.taskWindow = taskWindow;
            this.activityLog = new ActivityLog();
        }

        // Initializes the task assistant and displays the main menu
        public void Start()
        {
            ExitRequested = false;
            ShowMainMenu();
        }

        // Displays the main menu for the task assistant
        private void ShowMainMenu()
        {
            Output("\n🎯 [Task Assistant Menu]\n" +
                   "━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                   "1️⃣  Add a Task\n" +
                   "2️⃣  View All Tasks\n" +
                   "3️⃣  Mark Task as Completed\n" +
                   "4️⃣  Delete a Task\n" +
                   "5️⃣  Update a Task\n" +
                   "6️⃣  View Activity Log\n" +
                   "7️⃣  Exit Assistant\n" +
                   "━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                   "📥 Enter your choice (1–7):");
        }

        // Handles user input for the task assistant
        public void HandleInput(string userInput)
        {
            if (userInput.ToLower().Contains("show activity log") || userInput.ToLower().Contains("what have you done"))
            {
                DisplayActivityLog();
                return;
            }

            // If we are expecting a sub-input, handle it accordingly
            if (expectingTitle || expectingDescription || expectingReminder ||
                expectingUpdateId || updatingTask || expectingCompleteId || expectingDeleteId)
            {
                HandleSubInput(userInput);
                return;
            }

            // If input is not expecting a sub-input, process the main menu options
            if (int.TryParse(userInput, out int option))
            {
                switch (option)
                {
                    case 1: // Add a new task
                        Output("\n📝 What is the task title?");
                        expectingTitle = true;
                        return;
                    case 2: // View all tasks
                        Output("\n" + taskManager.GetFormattedTaskList());
                        ShowMainMenu();
                        return;
                    case 3: // Mark task as completed
                        Output("\n✅ Enter the Task ID to mark as completed:");
                        expectingCompleteId = true;
                        return;
                    case 4: // Delete a task
                        Output("\n🗑️ Enter the Task ID to delete:");
                        expectingDeleteId = true;
                        return;
                    case 5: // Update a task
                        Output("\n✏️ Enter the Task ID to update:");
                        expectingUpdateId = true;
                        return;
                    case 6: // View activity log
                        DisplayActivityLog();
                        return;
                    case 7: // Exit the task assistant
                        Output("\n👋 Exiting Task Assistant. Returning to the chatbot...");
                        ExitRequested = true;
                        activityLog.AddLog("👋 Task Assistant exited");
                        mainWindow.AppendToChat("👋 Task Assistant exited. Returning to the chatbot.");
                        return;
                    default: // Invalid option
                        Output("⚠️ Please enter a number between 1 and 7.");
                        return;
                }
            }
            else
            {
                Output("❌ Invalid input. Please enter a number from the menu.");
            }
        }


        // Handles sub-inputs based on the current state of the task assistant
        public void HandleSubInput(string userInput)
        {
            if (expectingTitle) // Handle title input 
            {
                tempTitle = userInput;
                Output("🗒️ Now enter a short description for the task:");
                expectingTitle = false;
                expectingDescription = true;
                return;
            }

            if (expectingDescription) // Handle description input
            {
                tempDescription = userInput;
                Output("⏰ Do you want to set a reminder? Enter date (dd/MM/yyyy) or enter '1' to skip:");
                expectingDescription = false;
                expectingReminder = true;
                return;
            }

            if (expectingReminder) // Handle reminder input
            {
                reminderDate = null;

                if (!string.IsNullOrWhiteSpace(userInput))
                {
                    // If user inputs "1" or some other special skip code, treat it as no date
                    if (userInput.Trim() == "1")
                    {
                        reminderDate = null; // user chooses no date
                    }
                    else if (!DateTime.TryParseExact(userInput, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime parsedDate))
                    {
                        Output("❌ Invalid format. Use dd/MM/yyyy or enter '1' to skip:");
                        return;
                    }
                    else if (parsedDate.Date < DateTime.Today)
                    {
                        Output("⚠️ Reminder can't be set in the past. Try a future date or enter '1' to skip:");
                        return;
                    }
                    else
                    {
                        reminderDate = parsedDate;
                    }
                }
                else
                {
                    Output("⚠️ Please enter a date in dd/MM/yyyy format or enter '1' to skip:");
                    return;
                }

                if (updatingTask)
                {
                    HandleUpdateTask();
                }
                else
                {
                    HandleAddTask();
                }

                ResetInputFlags();
                ShowMainMenu();
                return;
            }

            if (expectingCompleteId) // Handle complete task input
            {
                if (int.TryParse(userInput, out int completeId))
                {
                    Output(taskManager.CompleteTask(completeId)
                        ? "\n✅ Task marked as completed!\n"
                        : "❌ Task ID not found.");
                }
                else
                {
                    Output("❌ Invalid ID. Please enter a number.");
                }

                expectingCompleteId = false;
                ShowMainMenu();
                return;
            }

            if (expectingDeleteId) // Handle delete task input
            {
                if (int.TryParse(userInput, out int deleteId))
                {
                    Output(taskManager.DeleteTask(deleteId)
                        ? "\n🗑️ Task deleted successfully!\n"
                        : "❌ Task ID not found.");
                }
                else
                {
                    Output("❌ Invalid ID. Please enter a number.");
                }

                expectingDeleteId = false;
                ShowMainMenu();
                return;
            }

            if (expectingUpdateId) // Handle update task input
            {
                if (int.TryParse(userInput, out int updateId))
                {
                    var task = taskManager.GetTaskById(updateId);
                    if (task != null)
                    {
                        Output("\n✏️ Task found. Let's update it.\nEnter new title:");
                        taskIdToUpdate = updateId;
                        updatingTask = true;
                        expectingUpdateId = false;
                        expectingTitle = true;
                        return;
                    }
                    else
                    {
                        Output("❌ Task ID not found.");
                    }
                }
                else
                {
                    Output("❌ Invalid input. Enter a valid task ID.");
                }

                expectingUpdateId = false;
                ShowMainMenu();
                return;
            }

            Output("🤖 I didn’t understand that. Please use the menu.");
        }

        // Handles adding a new task
        private void HandleAddTask()
        {
            taskManager.AddTask(tempTitle, tempDescription, reminderDate);

            // Compose reminder info if set
            string reminderInfo = "";
            if (reminderDate.HasValue)
            {
                int daysFromNow = (reminderDate.Value.Date - DateTime.Today).Days;
                reminderInfo = $" (Reminder set for {daysFromNow} day{(daysFromNow == 1 ? "" : "s")} from now)";

                // Log reminder separately too
                activityLog.AddLog($"🔔 Reminder set: '{tempTitle}' on {reminderDate.Value:dd/MM/yyyy}");
            }

            activityLog.AddLog($"📌 Task added: '{tempTitle}' / '{tempDescription}'{reminderInfo}");
            Output("✅ Task added successfully!\n");
        }

        // Handles updating an existing task
        private void HandleUpdateTask()
        {
            bool success = taskManager.UpdateTask(taskIdToUpdate, tempTitle, tempDescription, reminderDate);
            
            // If the update was successful, reset the task ID to update
            if (success)
            {
                string reminderInfo = "";
                // Compose reminder info if set
                if (reminderDate.HasValue)
                {
                    int daysFromNow = (reminderDate.Value.Date - DateTime.Today).Days;
                    reminderInfo = $" (Reminder updated to {daysFromNow} day{(daysFromNow == 1 ? "" : "s")} from now)";
                    activityLog.AddLog($"🔔 Reminder updated: '{tempTitle}' on {reminderDate.Value:dd/MM/yyyy}");
                }
                activityLog.AddLog($"🔁 Task updated: ID {taskIdToUpdate} - '{tempTitle}' / '{tempDescription}'{reminderInfo}");
                Output("✅ Task updated successfully!\n");
            }
            else
            {
                Output("❌ Task update failed. Task not found.");
            }
        }

        // Handles marking a task as completed
        public void MarkTaskCompleted(int taskId)
        {
            if (taskManager.CompleteTask(taskId))
            {
                var task = taskManager.GetTaskById(taskId);
                activityLog.AddLog($"✔️ Task completed: '{task.Title}' (ID: {taskId})");
                Output("✅ Task marked as completed!\n");
            }
            else
            {
                Output("❌ Task ID not found.");
            }
        }

        // Displays the activity log of the task assistant
        private void DisplayActivityLog()
        {
            var logEntries = activityLog.GetLogEntries();
            Output("\n📜 [Activity Log]\n━━━━━━━━━━━━━━━\n");

            if (logEntries.Count == 0)
            {
                Output("No activities yet.");
            }
            else
            {
                int count = 1;
                foreach (var entry in logEntries)
                {
                    Output($"{count}. {entry}\n");
                    count++;
                }
            }

            Output("━━━━━━━━━━━━━━━\n");
            ShowMainMenu();
        }

        // Resets the input flags and temporary variables
        private void ResetInputFlags()
        {
            tempTitle = null;
            tempDescription = null;
            reminderDate = null;

            expectingTitle = false;
            expectingDescription = false;
            expectingReminder = false;
            updatingTask = false;
            taskIdToUpdate = -1;
        }

        // Sets a callback for output messages, allowing for custom handling of output
        public void SetOutputCallback(Action<string> callback)
        {
            outputCallback = callback;
        }

        // Outputs a message to the main window or through a callback if set
        private void Output(string message)
        {
            if (outputCallback != null)
                outputCallback(message);
            else
                mainWindow.AppendToChat(message);
        }

        // Logs the start and completion of a quiz
        public void LogQuizStarted()
        {
            activityLog.AddLog("🎮 Quiz started");
        }

        // Logs the completion of a quiz
        public void LogQuizCompleted()
        {
            activityLog.AddLog("🏆 Quiz completed");
        }

        // Sets the TaskWindow instance for the task assistant
        public void SetTaskWindow(TaskWindow window)
        {
            this.taskWindow = window;
        }

    }

}
