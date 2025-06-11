using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chatbot
{
    internal class UserInteraction
    {
        private readonly Action<string> appendToChat;

        public UserInteraction(Action<string> appendToChat)
        {
            this.appendToChat = appendToChat;
        }

        // Prompts the user to enter their name with validation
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

        // Validates if a string contains only digits
        private bool IsNumeric(string input)
        {
            return input.All(char.IsDigit);
        }

        // Validates if a string contains only alphabetic characters
        private bool IsAlpha(string input)
        {
            return input.All(char.IsLetter);
        }

        // Displays the personalized welcome message
        public void DisplayWelcomeMessage(string userName)
        {
            try
            {
                appendToChat("---------------------------------------------------");
                appendToChat("Welcome to Your Cybersecurity Assistant!");
                appendToChat("---------------------------------------------------");

                string welcomeMessage = $@"
+--------------------------------------------------+
|   Hello, {userName}!                             |
|                                                  |
|   I’m your Cyber Security Assistant – ready to   |
|   help you detect threats, answer questions,     |
|   and guide you through the digital world.       |
+--------------------------------------------------+
";
                appendToChat(welcomeMessage);
            }
            catch (Exception ex)
            {
                DisplayError($"An error occurred while displaying the welcome message: {ex.Message}");
            }
        }

        public string AskFavoriteTopic(string userInput)
        {
            try
            {
                string topic = userInput?.Trim();

                if (string.IsNullOrWhiteSpace(topic))
                {
                    appendToChat("You didn't enter anything. I'll take that as 'general cybersecurity'!");
                    return "general cybersecurity";
                }

                if (!topic.All(c => char.IsLetter(c) || char.IsWhiteSpace(c) || c == '-' || c == '_'))
                {
                    DisplayError("Hmm, that doesn't look like a valid topic. Please enter a topic using letters and spaces only.");
                    return null;  // invalid input
                }

                appendToChat($"Great! I'll keep that in mind: \"{topic}\" is your favorite cybersecurity topic.");
                return topic;
            }
            catch (Exception ex)
            {
                DisplayError($"Oops! Something went wrong while reading your input: {ex.Message}");
                return null;
            }
        }


        // Displays error messages
        private void DisplayError(string message)
        {
            appendToChat($"[Error] {message}");
        }
    }
}