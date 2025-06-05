using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chatbot
{
    internal class UserInteraction
    {
        // Simulates a typing effect when printing to console
        private void TypeLine(string line, int delay = 10)
        {
            foreach (char c in line)
            {
                Console.Write(c);
                Thread.Sleep(delay);
            }
            Console.WriteLine();
        }

        // Prompts the user to enter their name with validation
        public string AskUserName()
        {
            string name;

            while (true)
            {
                try
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("\nPlease enter your name: ");
                    Console.ResetColor();
                    name = Console.ReadLine()?.Trim();

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        DisplayError("Name cannot be empty. Please enter a valid name.");
                    }
                    else if (IsNumeric(name))
                    {
                        DisplayError("Name cannot be a number. Please enter a valid name.");
                    }
                    else if (!IsAlpha(name))
                    {
                        DisplayError("Name can only contain letters. Please enter a valid name.");
                    }
                    else
                    {
                        break;
                    }
                }
                catch (Exception ex)
                {
                    DisplayError($"An error occurred while asking for the name: {ex.Message}");
                }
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
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n---------------------------------------------------");
                TypeLine("    Welcome to Your Cybersecurity Assistant!", 20);
                Console.WriteLine("---------------------------------------------------");
                Console.ResetColor();

                string welcomeMessage = $@"
+--------------------------------------------------+
|   Hello, {userName}!                             |
|                                                  |
|   I’m your Cyber Security Assistant – ready to   |
|   help you detect threats, answer questions,     |
|   and guide you through the digital world.       |
+--------------------------------------------------+
";
                Console.ForegroundColor = ConsoleColor.Green;
                TypeLine(welcomeMessage, 20);
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                DisplayError($"An error occurred while displaying the welcome message: {ex.Message}");
            }
        }

        // Asks user for their favorite cybersecurity topic with input validation
        public string AskFavoriteTopic()
        {
            while (true)
            {
                try
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    TypeLine("\nWhat's your favorite cybersecurity topic? ", 15);
                    Console.ResetColor();

                    Console.Write("Topic: ");
                    string topic = Console.ReadLine()?.Trim();

                    if (string.IsNullOrWhiteSpace(topic))
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        TypeLine("You didn't enter anything. I'll take that as 'general cybersecurity'!", 15);
                        Console.ResetColor();
                        return "general cybersecurity";
                    }

                    if (!topic.All(c => char.IsLetter(c) || char.IsWhiteSpace(c) || c == '-' || c == '_'))
                    {
                        DisplayError("Hmm, that doesn't look like a valid topic. Please enter a topic using letters and spaces only.");
                        continue;
                    }

                    Console.ForegroundColor = ConsoleColor.Green;
                    TypeLine($"Great! I'll keep that in mind: \"{topic}\" is your favorite cybersecurity topic.", 15);
                    Console.ResetColor();
                    return topic;
                }
                catch (Exception ex)
                {
                    DisplayError($"Oops! Something went wrong while reading your input: {ex.Message}");
                }
            }
        }

        // Displays error messages in red with typing effect
        private void DisplayError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            TypeLine($"[Error] {message}", 15);
            Console.ResetColor();
        }
    }
}