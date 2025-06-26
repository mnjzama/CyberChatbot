using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows;

namespace Chatbot
{
    internal class AsciiDisplay
    {
        private readonly string asciiArtPath = "art/asciiart.txt";
        private readonly Action<Inline> appendToChat;

        // Define a color palette
        Brush[] colors = new Brush[]
        {
                Brushes.DarkRed,
                Brushes.OrangeRed,
                Brushes.Goldenrod,
                Brushes.ForestGreen,
                Brushes.Teal,
                Brushes.MediumBlue,
                Brushes.DarkViolet,
                Brushes.DeepPink
        };

        // Constructor that initializes the action to append text to the chat
        public AsciiDisplay(Action<Inline> appendToChat)
        {
            this.appendToChat = appendToChat;
        }

        // Method to display the ASCII art header
        public void ShowHeader()
        {
            try
            {
                if (File.Exists(asciiArtPath))
                {
                    string[] lines = File.ReadAllLines(asciiArtPath);

                    for (int i = 0; i < lines.Length; i++)
                    {
                        var run = new Run(lines[i] + "\n")
                        {
                            Foreground = colors[i % colors.Length]
                        };
                        appendToChat(run);
                    }
                }
                else
                {
                    appendToChat(new Run("ASCII art file not found at: " + asciiArtPath) { Foreground = Brushes.Red });
                }
            }
            catch (Exception ex)
            {
                appendToChat(new Run("Error loading ASCII art: " + ex.Message) { Foreground = Brushes.Red });
            }

            string message = "WELCOME TO THE CYBERSECURITY AWARENESS CHATBOT";
            string[] words = message.Split(' ');

            // Add leading spacing/tabs
            appendToChat(new Run("\n\t\t\t\t"));

            for (int i = 0; i < words.Length; i++)
            {
                var run = new Run(words[i] + " ")
                {
                    Foreground = colors[i % colors.Length],
                    FontWeight = FontWeights.Bold
                };
                appendToChat(run);
            }

            // Add a newline at the end
            appendToChat(new Run("\n"));
        }
    }
}