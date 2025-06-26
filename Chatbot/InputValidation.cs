using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chatbot
{
    internal class InputValidation
    {
        private readonly Dictionary<string, string> invalidResponses;

        public string EmptyResponse => invalidResponses["empty"];
        public string ShortInputResponse => invalidResponses["short"];
        public string NoErrorResponse => ""; // empty string means no validation error

        // Define a delegate type for validation messages
        public delegate void ValidationResultHandler(string message);

        // Declare an event based on the delegate
        public event ValidationResultHandler? OnValidationResult;

        public InputValidation()
        {
            invalidResponses = new Dictionary<string, string>()
        {
            { "empty", "You didn’t enter anything. Try typing a question." },
            { "short", "Your message is a bit short. Could you please provide more details?" }
        };
        }

        public string ValidateInput(string userInput)
        {
            if (string.IsNullOrWhiteSpace(userInput))
            {
                OnValidationResult?.Invoke(EmptyResponse);
                return EmptyResponse;
            }

            userInput = userInput.Trim();

            if (userInput.Length < 3)
            {
                OnValidationResult?.Invoke(ShortInputResponse);
                return ShortInputResponse;
            }

            // No validation errors
            OnValidationResult?.Invoke(NoErrorResponse);
            return NoErrorResponse;
        }
    }
}

