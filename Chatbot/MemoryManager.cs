using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chatbot
{
    public class MemoryManager
    {
        private readonly Dictionary<string, string> userMemory;

        public MemoryManager()
        {
            userMemory = new Dictionary<string, string>();
        }

        // Stores or updates memory for a given key
        public void SetMemory(string key, string value)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(key))
                    throw new ArgumentException("Memory key cannot be null or whitespace.");
                if (value == null)
                    throw new ArgumentNullException(nameof(value), "Memory value cannot be null.");

                if (userMemory.ContainsKey(key))
                {
                    userMemory[key] = value;
                }
                else
                {
                    userMemory.Add(key, value);
                }
            }
            catch (Exception ex)
            {
                DisplayError($"Error setting memory: {ex.Message}");
            }
        }

        // Retrieves stored memory for a given key
        public string GetMemory(string key)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(key))
                    throw new ArgumentException("Memory key cannot be null or whitespace.");

                return userMemory.TryGetValue(key, out var value) ? value : null;
            }
            catch (Exception ex)
            {
                DisplayError($"Error retrieving memory: {ex.Message}");
                return null;
            }
        }

        // Checks whether memory exists for a given key
        public bool HasMemory(string key)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(key))
                    return false;

                return userMemory.ContainsKey(key);
            }
            catch (Exception ex)
            {
                DisplayError($"Error checking memory: {ex.Message}");
                return false;
            }
        }

        // Displays errors in red with simulated typing effect
        private void DisplayError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            foreach (char c in message)
            {
                Console.Write(c);
                Thread.Sleep(10); // Typing effect
            }
            Console.WriteLine();
            Console.ResetColor();
        }
    }
}
