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
        private MainWindow mainWindow; // reference to your main UI window
        //private ActivityLog activityLog; // Log for actions
        public bool ExitRequested { get; private set; } = false;

        private Action<string> outputCallback;

        private bool expectingUpdateId = false;
        private bool expectingNewTitle = false;
        private bool expectingNewDescription = false;
        private bool expectingNewReminder = false;
        private int updateTaskId;

        //private bool expectingUpdateId = false;
        private bool updatingTask = false;
        private int taskIdToUpdate = -1;



        public TaskAssistant(TaskManager taskManager, MainWindow mainWindow)
        {
            this.taskManager = taskManager;
            this.mainWindow = mainWindow;
            //this.activityLog = new ActivityLog();
        }

        public void Start()
        {
            ExitRequested = false;
            ShowMainMenu();
        }

        private void ShowMainMenu()
        {
            Output("----- Task Assistant -----\n" +
                   "1. Add a Task\n" +
                   "2. View Tasks\n" +
                   "3. Complete a Task\n" +
                   "4. Delete a Task\n" +
                   "5. Update a Task\n" +
                   "6. Show Activity Log\n" +
                   "7. Exit Assistant\n" +
                   "Please select an option (1-7):");
        }

        public void HandleInput(string userInput)
        {
            // Handle the command to show the activity log
            /*if (userInput.ToLower().Contains("show activity log") || userInput.ToLower().Contains("what have you done for me"))
            {
                DisplayActivityLog();
                return;
            }*/

            // Handle other inputs (tasks, delete, update, etc.)
            if (expectingTitle || expectingDescription || expectingReminder)
            {
                HandleSubInput(userInput);
                return;
            }

            // Main menu options
            int option;
            if (int.TryParse(userInput, out option))
            {
                switch (option)
                {
                    case 1:
                        Output("Please enter the task title:");
                        expectingTitle = true;
                        return;
                    case 2:
                        Output(taskManager.GetFormattedTaskList());
                        ShowMainMenu();
                        return;
                    case 3:
                        Output("Enter the ID of the task to mark as completed:");
                        expectingDescription = true;
                        return;
                    case 4:
                        Output("Enter the ID of the task to delete:");
                        expectingDescription = true;
                        return;
                    case 5:
                        Output("Enter the ID of the task you want to update:");
                        expectingUpdateId = true;
                        return;
                    /*case 6:
                        DisplayActivityLog();
                        return;*/
                    case 7:
                        Output("Exiting Task Assistant. Returning to main chatbot.");
                        return;
                    default:
                        Output("Invalid option. Please select a number between 1 and 7.");
                        return;
                }
            }
            else
            {
                Output("Please enter a valid option number from the menu.");
            }
        }


        // For simplicity, flags to track multi-step flows:
        private bool expectingTitle = false;
        private bool expectingDescription = false;
        private bool expectingReminder = false;
        private string tempTitle;
        private string tempDescription;
        private DateTime? reminderDate = null;

        private bool expectingCompleteId = false;
        private bool expectingDeleteId = false;

        public void HandleSubInput(string userInput)
        {
            // ─── ADD or UPDATE: TITLE ────────────────────────
            if (expectingTitle)
            {
                tempTitle = userInput;
                Output("Enter a description for the task:");
                expectingTitle = false;
                expectingDescription = true;
                return;
            }

            // ─── ADD or UPDATE: DESCRIPTION ──────────────────
            if (expectingDescription)
            {
                tempDescription = userInput;
                Output("Enter a reminder date (dd/MM/yyyy) or press Enter to skip:");
                expectingDescription = false;
                expectingReminder = true;
                return;
            }

            // ─── ADD or UPDATE: REMINDER DATE + SAVE ─────────
            if (expectingReminder)
            {
                reminderDate = null; // use the class-level variable

                if (!string.IsNullOrWhiteSpace(userInput))
                {
                    if (!DateTime.TryParseExact(
                            userInput, "dd/MM/yyyy",
                            null,
                            System.Globalization.DateTimeStyles.None,
                            out DateTime parsedDate))
                    {
                        Output("Invalid date format. Please enter the date as dd/MM/yyyy or press Enter to skip:");
                        return; // remain in reminder input state
                    }

                    if (parsedDate.Date < DateTime.Today)
                    {
                        Output("The reminder date cannot be in the past. Please enter a valid future date or press Enter to skip:");
                        return;
                    }

                    reminderDate = parsedDate;
                }

                if (updatingTask)  // ♦ CALL UPDATE METHOD ♦
                {
                    HandleUpdateTask();
                }
                else  // ♦ CALL ADD METHOD ♦
                {
                    HandleAddTask();
                }

                // Reset all input flags
                tempTitle = null;
                tempDescription = null;
                reminderDate = null;
                expectingReminder = false;

                // Go back to the main menu
                ShowMainMenu();
                return;
            }

            // ─── COMPLETE ─────────────────────────────────────
            if (expectingCompleteId)
            {
                if (int.TryParse(userInput, out int completeId))
                {
                    Output(taskManager.CompleteTask(completeId)
                          ? "Task marked as completed."
                          : "Task ID not found.");
                }
                else
                {
                    Output("Invalid ID.");
                }

                expectingCompleteId = false;
                ShowMainMenu();
                return;
            }

            // ─── DELETE ───────────────────────────────────────
            if (expectingDeleteId)
            {
                if (int.TryParse(userInput, out int deleteId))
                {
                    Output(taskManager.DeleteTask(deleteId)
                          ? "Task deleted successfully."
                          : "Task ID not found.");
                }
                else
                {
                    Output("Invalid ID.");
                }

                expectingDeleteId = false;
                ShowMainMenu();
                return;
            }

            // ─── UPDATE: ID SELECTION ─────────────────────────
            if (expectingUpdateId)
            {
                if (int.TryParse(userInput, out int updateId))
                {
                    var task = taskManager.GetTaskById(updateId);
                    if (task != null)
                    {
                        taskIdToUpdate = updateId;
                        updatingTask = true;
                        expectingUpdateId = false;

                        Output("Enter new title for the task:");
                        expectingTitle = true;
                        return;
                    }
                    else
                    {
                        Output("Task ID not found. Please provide a valid task ID.");
                    }
                }
                else
                {
                    Output("Invalid ID. Please enter a valid task ID.");
                }

                expectingUpdateId = false;
                ShowMainMenu();
                return;
            }

            // ─── FALLBACK ─────────────────────────────────────
            Output("I didn’t quite understand that. Please select an option from the menu.");
        }

        // Handle adding a new task
        private void HandleAddTask()
        {
            taskManager.AddTask(tempTitle, tempDescription, reminderDate);

            // Log task addition
            //activityLog.AddLog($"Task added: {tempTitle}");

            Output("Task added successfully!");
        }

        // Handle updating an existing task
        private void HandleUpdateTask()
        {
            bool success = taskManager.UpdateTask(taskIdToUpdate, tempTitle, tempDescription, reminderDate);
            if (success)
            {
                // Log task update action
                //activityLog.AddLog($"Task updated: ID {taskIdToUpdate} - {tempTitle}");

                Output("Task updated successfully!");
                updatingTask = false;
                taskIdToUpdate = -1; // Reset task ID after successful update
            }
            else
            {
                Output("Task update failed. Task not found. Please check the task ID and try again.");
                // Keep the task updating flag to re-prompt for correct task ID
            }
        }



        // Display the Activity Log
        /*private void DisplayActivityLog()
        {
            //var logEntries = activityLog.GetLogEntries();

            Output("----- Activity Log -----");
            foreach (var entry in logEntries)
            {
                Output(entry);
            }
            Output("----- End of Log -----");
            ShowMainMenu();
        }*/

        private bool IsValidReminderDate(DateTime? reminderDate)
        {
            if (reminderDate == null)
            {
                return true; // Optional reminder
            }
            return reminderDate.Value.Date >= DateTime.Today;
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
    }
}
