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
        private readonly string audioFilePath;
        private readonly Action<string> appendToChat;

        public VoiceGreeting(string path, Action<string> appendToChat)
        {
            audioFilePath = path;
            this.appendToChat = appendToChat;
        }

        public void PlayGreeting()
        {
            string quote = "In the world of cybersecurity, the best defense is a good offense — stay ahead of the threat. - Mandlenkosi Njabulo Zama";
            appendToChat(quote);

            try
            {
                using (SoundPlayer player = new SoundPlayer(audioFilePath))
                {
                    player.Load();
                    player.PlaySync();
                }

                string greetingDone = "\t\t\tVoice greeting completed. Welcome to your Cyber Chatbot!";
                appendToChat(greetingDone);
            }
            catch (Exception ex)
            {
                appendToChat($"Error playing greeting: {ex.Message}");
            }

            appendToChat("\n");
        }
    }
}