using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Media;

namespace Chatbot
{
    public class VoiceGreeting
    {
        // Path to the audio file for the greeting
        private readonly string audioFilePath;

        // Constructor to initialize the audio file path
        public VoiceGreeting(string path)
        {
            audioFilePath = path;
        }

        // Method to play the greeting audio and display a message with typing effect
        public void PlayGreeting()
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            string quote = "In the world of cybersecurity, the best defense is a good offense — stay ahead of the threat. - Mandlenkosi Njabulo Zama";
            Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");
            foreach (char c in quote)
            {
                Console.Write(c);
                Thread.Sleep(20);
            }
            Console.WriteLine();
            Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");
            Console.ResetColor();

            try
            {
                using (SoundPlayer player = new SoundPlayer(audioFilePath))
                {
                    player.Load();
                    player.PlaySync(); // Wait for audio to finish before continuing
                }

                // Typing effect for confirmation message
                string greetingDone = "\t\t\tVoice greeting completed. Welcome to your Cyber Chatbot!";
                foreach (char c in greetingDone)
                {
                    Console.Write(c);
                    Thread.Sleep(15);
                }
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error playing greeting: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine(); // Spacing
        }
    }
}