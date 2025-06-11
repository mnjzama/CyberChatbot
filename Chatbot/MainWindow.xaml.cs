using System;
using System.Text;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Chatbot
{
    public partial class MainWindow : Window
    {
        private VoiceGreeting voiceGreeting;
        private AsciiDisplay asciiDisplay;
        private UserInteraction userInteraction;
        private MemoryManager memoryManager;
        private ResponseSystem responseSystem;
        private SentimentDetection sentimentDetection; // Create an instance of SentimentDetection
        private SentimentDetection.SentimentAnalysisDelegate sentimentAnalyzer;
        private string _userName;
        private string _favoriteTopic;
        private bool _awaitingNameInput = false;
        private bool _awaitingFavoriteTopicInput = false;
        private bool _awaitingExitConfirmation = false;


        public MainWindow()
        {
            InitializeComponent();

            // Initialize components with UI callback
            voiceGreeting = new VoiceGreeting("audio/greeting.wav", AppendToChat);
            asciiDisplay = new AsciiDisplay(AppendToChat);
            userInteraction = new UserInteraction(AppendToChat);
            memoryManager = new MemoryManager(AppendToChat);

            // Initialize sentiment detection and sentiment analyzer delegate
            sentimentDetection = new SentimentDetection(); // Instantiate SentimentDetection
            sentimentAnalyzer = new SentimentDetection.SentimentAnalysisDelegate(sentimentDetection.AnalyzeSentiment);

            // Initialize response system with all dependencies
            responseSystem = new ResponseSystem(sentimentAnalyzer, memoryManager, this);

            // Play greeting and show header
            asciiDisplay.ShowHeader();
            voiceGreeting.PlayGreeting();

            // Prompt for user's name
            PromptForName();
        }

        private void PromptForName()
        {
            AppendToChat("Please enter your name:");
            _awaitingNameInput = true;
        }

        private void PromptForFavoriteTopic()
        {
            AppendToChat("What's your favorite cybersecurity topic?");
            _awaitingFavoriteTopicInput = true;
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string userMessage = UserInput.Text.Trim();
            if (string.IsNullOrEmpty(userMessage))
                return;

            // Right after trimming the message
            AppendToChat($"{(_userName ?? "User")}: {userMessage}");

            if (_awaitingExitConfirmation)
            {
                if (userMessage == "1")
                {
                    AppendToChat("\nGoodbye! Stay safe online.");
                    Application.Current.Shutdown();  // Closes the app
                }
                else if (userMessage == "2")
                {
                    AppendToChat("\nOkay, let's keep chatting!");
                    _awaitingExitConfirmation = false;
                }
                else
                {
                    AppendToChat("Please enter 1 to exit or 2 to continue.");
                }
            }
            else if (_awaitingNameInput)
            {
                string validatedName = userInteraction.AskUserName(userMessage);
                if (validatedName != null)
                {
                    _userName = validatedName;
                    userInteraction.DisplayWelcomeMessage(_userName);
                    _awaitingNameInput = false;
                    PromptForFavoriteTopic();
                }
                else
                {
                    AppendToChat("Please enter a valid name to continue.");
                }
            }
            else if (_awaitingFavoriteTopicInput)
            {
                string validatedTopic = userInteraction.AskFavoriteTopic(userMessage);
                if (validatedTopic != null)
                {
                    _favoriteTopic = validatedTopic;
                    memoryManager.SetMemory("favoriteTopic", _favoriteTopic);
                    _awaitingFavoriteTopicInput = false;
                    AppendToChat($"Now that we know your favorite topic is \"{_favoriteTopic}\", ask me anything!");
                }
                else
                {
                    AppendToChat("Please enter a valid topic to continue.");
                }
            }
            else
            {
                if (userMessage.ToLower() == "exit")
                {
                    AppendToChat("\nAre you sure you want to exit?\n1. Yes\n2. No\nEnter your choice:");
                    _awaitingExitConfirmation = true;
                }
                else
                {
                    responseSystem.GetResponse(userMessage); // Generate the bot's response
                    AppendToChat("\nAsk me something (or type 'exit' to quit):"); // Prompt user again
                }
            }
            UserInput.Clear();
        }


        public void AppendToChat(string message)
        {
            Chat.Inlines.Add(new Run(message + "\n")
            {
                Foreground = Brushes.Black,
                FontWeight = FontWeights.Normal
            });
        }
    }
}