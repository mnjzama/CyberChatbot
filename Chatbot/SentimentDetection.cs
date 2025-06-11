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
        public string AnalyzeSentiment(string input)
        {
            input = input.ToLower();
            foreach (var kvp in sentimentKeywords)
            {
                foreach (var keyword in kvp.Value)
                {
                    if (input.Contains(keyword))
                    {
                        return kvp.Key;
                    }
                }
            }
            return "neutral";
        }

        // Returns the sentiment detection method as a delegate
        public SentimentAnalysisDelegate GetAnalyzer()
        {
            return new SentimentAnalysisDelegate(AnalyzeSentiment);
        }
    }
}

