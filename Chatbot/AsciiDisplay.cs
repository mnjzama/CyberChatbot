using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chatbot
{
    internal class AsciiDisplay
    {
        private readonly string asciiArtPath = "art/asciiart.txt";

        // Method to display the ASCII art header
        public void ShowHeader()
        {
            try
            {
                // Load ASCII art from file
                if (File.Exists(asciiArtPath))
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    string asciiArt = File.ReadAllText(asciiArtPath);
                    Console.WriteLine(asciiArt);
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("ASCII art file not found at: " + asciiArtPath);
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error loading ASCII art: " + ex.Message);
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            TypeLine("\t\t\tWELCOME ");

            Console.ForegroundColor = ConsoleColor.DarkGreen;
            TypeLine("TO ");

            Console.ForegroundColor = ConsoleColor.DarkRed;
            TypeLine("THE ");

            Console.ForegroundColor = ConsoleColor.DarkBlue;
            TypeLine("CYBERSECURITY ");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            TypeLine("AWARENESS ");
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            TypeLine("CHATBOT");
            Console.ResetColor();

            Console.WriteLine("\n");
        }

        // Typing effect method
        private void TypeLine(string line, int delay = 10)
        {
            foreach (char c in line)
            {
                Console.Write(c);
                Thread.Sleep(delay);
            }
        }
    }
}