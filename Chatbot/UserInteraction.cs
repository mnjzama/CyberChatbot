using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows;

namespace Chatbot
{
    internal class UserInteraction
    {
        private readonly Action<Inline> appendToChat;

        // Constructor that initializes the action to append text to the chat
        public UserInteraction(Action<Inline> appendToChat)
        {
            this.appendToChat = appendToChat;
        }

        // Asks the user for their name and validates it
        public string AskUserName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                DisplayError("Name cannot be empty. Please enter a valid name.");
                return null;
            }
            else if (IsNumeric(name))
            {
                DisplayError("Name cannot be a number. Please enter a valid name.");
                return null;
            }
            else if (!IsAlpha(name))
            {
                DisplayError("Name can only contain letters. Please enter a valid name.");
                return null;
            }

            return name;
        }

        private bool IsNumeric(string input)
        {
            return input.All(char.IsDigit);
        }

        private bool IsAlpha(string input)
        {
            return input.All(char.IsLetter);
        }

        // Displays a welcome message in the chat window
        public void DisplayWelcomeMessage(string userName)
        {
            try
            {
                AppendColoredLine("---------------------------------------------------", Brushes.SlateGray);
                AppendColoredLine("Welcome to Your Cybersecurity Assistant!", Brushes.DarkCyan, FontWeights.Bold);
                AppendColoredLine("---------------------------------------------------", Brushes.SlateGray);

                var messageLines = new[]
                {
                "+--------------------------------------------------+",
                $"|   Hello, {userName}!                             |",
                "|                                                  |",
                "|   I’m your Cyber Security Assistant – ready to   |",
                "|   help you detect threats, answer questions,     |",
                "|   and guide you through the digital world.       |",
                "+--------------------------------------------------+"
            };

                foreach (string line in messageLines)
                {
                    AppendColoredLine(line, Brushes.DarkMagenta);
                }
            }
            catch (Exception ex)
            {
                DisplayError($"An error occurred while displaying the welcome message: {ex.Message}");
            }
        }

        // Asks the user for their favorite cybersecurity topic
        public string AskFavoriteTopic(string userInput)
        {
            try
            {
                string topic = userInput?.Trim();

                // If the user didn't enter anything, default to "general cybersecurity"
                if (string.IsNullOrWhiteSpace(topic))
                {
                    AppendColoredLine("You didn't enter anything. I'll take that as 'general cybersecurity'!", Brushes.DarkOrange);
                    return "general cybersecurity";
                }

                if (!topic.All(c => char.IsLetter(c) || char.IsWhiteSpace(c) || c == '-' || c == '_'))
                {
                    DisplayError("Hmm, that doesn't look like a valid topic. Please enter a topic using letters and spaces only.");
                    return null;
                }

                AppendColoredLine($"Great! I'll keep that in mind: \"{topic}\" is your favorite cybersecurity topic.", Brushes.SeaGreen);
                return topic;
            }
            catch (Exception ex)
            {
                DisplayError($"Oops! Something went wrong while reading your input: {ex.Message}");
                return null;
            }
        }

        // Displays an error message in red in the chat window
        private void DisplayError(string message)
        {
            AppendColoredLine($"[Error] {message}", Brushes.Red, FontWeights.Bold);
        }

        // Appends a colored line to the chat
        private void AppendColoredLine(string message, Brush color, FontWeight? weight = null)
        {
            var run = new Run(message + "\n")
            {
                Foreground = color
            };

            if (weight.HasValue)
                run.FontWeight = weight.Value;

            appendToChat(run);
        }
    }
}