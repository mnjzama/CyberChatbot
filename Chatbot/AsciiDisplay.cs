using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chatbot
{
    internal class AsciiDisplay
    {
        private readonly string asciiArtPath = "art/asciiart.txt";
        private readonly Action<string> appendToChat;

        public AsciiDisplay(Action<string> appendToChat)
        {
            this.appendToChat = appendToChat;
        }

        public void ShowHeader()
        {
            try
            {
                if (File.Exists(asciiArtPath))
                {
                    string asciiArt = File.ReadAllText(asciiArtPath);
                    appendToChat(asciiArt);
                }
                else
                {
                    appendToChat("ASCII art file not found at: " + asciiArtPath);
                }
            }
            catch (Exception ex)
            {
                appendToChat("Error loading ASCII art: " + ex.Message);
            }

            appendToChat("\n\t\t\tWELCOME TO THE CYBERSECURITY AWARENESS CHATBOT\n");
            //appendToChat("\n");
        }
    }
}