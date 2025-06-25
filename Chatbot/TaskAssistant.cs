using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public TaskAssistant(TaskManager taskManager, MainWindow mainWindow, TaskWindow taskWindow)
        {
            this.taskManager = taskManager;
            this.mainWindow = mainWindow;
            this.taskWindow = taskWindow;
            this.activityLog = new ActivityLog();
        }


        public void Start()
        {
            ExitRequested = false;
            ShowMainMenu();
        }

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

        public void HandleInput(string userInput)
        {
            if (userInput.ToLower().Contains("show activity log") || userInput.ToLower().Contains("what have you done"))
            {
                DisplayActivityLog();
                return;
            }

            if (expectingTitle || expectingDescription || expectingReminder ||
                expectingUpdateId || updatingTask || expectingCompleteId || expectingDeleteId)
            {
                HandleSubInput(userInput);
                return;
            }

            if (int.TryParse(userInput, out int option))
            {
                switch (option)
                {
                    case 1:
                        Output("\n📝 What is the task title?");
                        expectingTitle = true;
                        return;
                    case 2:
                        Output("\n" + taskManager.GetFormattedTaskList());
                        ShowMainMenu();
                        return;
                    case 3:
                        Output("\n✅ Enter the Task ID to mark as completed:");
                        expectingCompleteId = true;
                        return;
                    case 4:
                        Output("\n🗑️ Enter the Task ID to delete:");
                        expectingDeleteId = true;
                        return;
                    case 5:
                        Output("\n✏️ Enter the Task ID to update:");
                        expectingUpdateId = true;
                        return;
                    case 6:
                        DisplayActivityLog();
                        return;
                    case 7:
                        Output("\n👋 Exiting Task Assistant. Returning to the chatbot...");
                        ExitRequested = true;
                        taskWindow?.Close();
                        return;
                    default:
                        Output("⚠️ Please enter a number between 1 and 7.");
                        return;
                }
            }
            else
            {
                Output("❌ Invalid input. Please enter a number from the menu.");
            }
        }

        public void HandleSubInput(string userInput)
        {
            if (expectingTitle)
            {
                tempTitle = userInput;
                Output("🗒️ Now enter a short description for the task:");
                expectingTitle = false;
                expectingDescription = true;
                return;
            }

            if (expectingDescription)
            {
                tempDescription = userInput;
                Output("⏰ Do you want to set a reminder? Enter date (dd/MM/yyyy) or press Enter to skip:");
                expectingDescription = false;
                expectingReminder = true;
                return;
            }

            if (expectingReminder)
            {
                reminderDate = null;

                if (!string.IsNullOrWhiteSpace(userInput))
                {
                    if (!DateTime.TryParseExact(userInput, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime parsedDate))
                    {
                        Output("❌ Invalid format. Use dd/MM/yyyy or press Enter to skip:");
                        return;
                    }
                    if (parsedDate.Date < DateTime.Today)
                    {
                        Output("⚠️ Reminder can't be set in the past. Try a future date:");
                        return;
                    }

                    reminderDate = parsedDate;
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

            if (expectingCompleteId)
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

            if (expectingDeleteId)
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

            if (expectingUpdateId)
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

        private void HandleUpdateTask()
        {
            bool success = taskManager.UpdateTask(taskIdToUpdate, tempTitle, tempDescription, reminderDate);
            if (success)
            {
                string reminderInfo = "";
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

        public void SetOutputCallback(Action<string> callback)
        {
            outputCallback = callback;
        }

        private void Output(string message)
        {
            if (outputCallback != null)
                outputCallback(message);
            else
                mainWindow.AppendToChat(message);
        }

        public void LogQuizStarted()
        {
            activityLog.AddLog("🎮 Quiz started");
        }

        public void LogQuizCompleted()
        {
            activityLog.AddLog("🏆 Quiz completed");
        }

        public void SetTaskWindow(TaskWindow window)
        {
            this.taskWindow = window;
        }

    }

}
