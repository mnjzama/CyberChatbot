using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Media;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows;

namespace Chatbot
{
    public class VoiceGreeting
    {
        private readonly string audioFilePath;
        private readonly Action<Inline> appendToChat;

        // Constructor that initializes the audio file path and the action to append text to the chat
        public VoiceGreeting(string path, Action<Inline> appendToChat)
        {
            audioFilePath = path;
            this.appendToChat = appendToChat;
        }

        // Plays the greeting audio and displays a quote
        public void PlayGreeting()
        {
            string quote = "\t\t\tEncrypt everything, expose nothing. - Mandlenkosi Njabulo Zama";
            AppendColoredText(quote);

            try
            {
                using (SoundPlayer player = new SoundPlayer(audioFilePath))
                {
                    player.Load();
                    player.PlaySync();
                }

                string greetingDone = "\t\t\t\tVoice greeting completed. Welcome to your CyberBot!";
                AppendColoredText(greetingDone);
            }
            catch (Exception ex)
            {
                AppendColoredText($"Error playing greeting: {ex.Message}");
            }

            // Add a newline run
            appendToChat(new Run("\n"));
        }

        // Appends colored text to the chat
        private void AppendColoredText(string text)
        {
            var colors = new Brush[]
            {
            Brushes.DarkMagenta,
            Brushes.DarkCyan,
            Brushes.OrangeRed,
            Brushes.ForestGreen,
            Brushes.SteelBlue,
            Brushes.Goldenrod,
            Brushes.MediumVioletRed
            };

            string[] words = text.Split(' ');

            // Add leading spacing/tabs
            for (int i = 0; i < words.Length; i++)
            {
                var run = new Run(words[i] + (i == words.Length - 1 ? "" : " "))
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