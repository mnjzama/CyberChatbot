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
                return EmptyResponse;

            userInput = userInput.Trim();

            if (userInput.Length < 3)
                return ShortInputResponse;

            // For all other inputs, return empty string to allow normal response flow
            return NoErrorResponse;
        }
    }
}

