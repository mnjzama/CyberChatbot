using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chatbot
{
    internal class SentimentDetection
    {
        // Define a delegate for analyzing sentiment
        public delegate string SentimentAnalysisDelegate(string input);

        private readonly Dictionary<string, List<string>> sentimentKeywords;

        public SentimentDetection()
        {
            // Initialize keywords grouped by sentiment category
            sentimentKeywords = new Dictionary<string, List<string>>()
        {
            { "worried", new List<string> { "worried", "anxious", "scared", "nervous", "concerned" } },
            { "curious", new List<string> { "curious", "interested", "wonder", "want to know", "learning" } },
            { "frustrated", new List<string> { "frustrated", "confused", "lost", "angry", "tired", "don't get it" } }
        };
        }

        // Detect sentiment from user input based on keyword matches
        public string DetectSentiment(string userInput)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userInput))
                {
                    throw new ArgumentException("Input for sentiment detection cannot be null or empty.");
                }

                string loweredInput = userInput.ToLower();

                // Check for matching sentiment keywords
                foreach (var sentiment in sentimentKeywords)
                {
                    foreach (var keyword in sentiment.Value)
                    {
                        if (loweredInput.Contains(keyword))
                        {
                            return sentiment.Key;
                        }
                    }
                }

                // No match found: default to neutral
                return "neutral";
            }
            catch (ArgumentException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                TypeLine($"[Sentiment Error] {ex.Message}");
                Console.ResetColor();
                return "neutral";
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                TypeLine($"[Unexpected Error] {ex.Message}");
                Console.ResetColor();
                return "neutral";
            }
        }

        // Returns the sentiment detection method as a delegate
        public SentimentAnalysisDelegate GetAnalyzer()
        {
            return new SentimentAnalysisDelegate(DetectSentiment);
        }

        // Helper method to simulate typing effect
        private void TypeLine(string message, int delay = 10)
        {
            foreach (char c in message)
            {
                Console.Write(c);
                Thread.Sleep(delay);
            }
            Console.WriteLine();
        }
    }

}
