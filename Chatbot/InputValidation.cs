using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chatbot
{
    internal class InputValidation
    {
        // Dictionary to store invalid inputs and responses
        private Dictionary<string, string> invalidResponses;

        public InputValidation()
        {
            try
            {
                // Initialize dictionary with invalid inputs and corresponding responses
                invalidResponses = new Dictionary<string, string>()
            {
                { "empty", "You didn’t enter anything. Try typing a question." },
                { "unknown", "I didn’t quite understand that. Could you rephrase your question?" }
            };
            }
            catch (ArgumentException ex)
            {
                // Throw a more specific ArgumentException when dictionary initialization fails
                throw new ArgumentException("Error initializing input validation: Invalid dictionary data.", ex);
            }
        }

        // Validates the user input, returns appropriate response based on input type
        public string ValidateInput(string userInput)
        {
            try
            {
                // Trim any excess spaces from the input
                userInput = userInput.Trim();

                // If the input is empty, return the 'empty' response
                if (string.IsNullOrWhiteSpace(userInput))
                {
                    return invalidResponses["empty"];
                }

                // If the input is unrecognized, return the 'unknown' response
                return invalidResponses["unknown"];
            }
            catch (ArgumentException ex)
            {
                // Handle argument-related errors explicitly
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error validating input: {ex.Message}");
                Console.ResetColor();
                return "An error occurred while validating the input."; // Default error message
            }
        }
    }
}
