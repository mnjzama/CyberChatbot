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
        private SentimentDetection sentimentDetection;
        private SentimentDetection.SentimentAnalysisDelegate sentimentAnalyzer;

        private TaskManager taskManager;
        public TaskAssistant taskAssistant;
        public TaskWindow taskWindow;

        private string _userName;
        private string _favoriteTopic;
        private bool _awaitingNameInput = false;
        private bool _awaitingFavoriteTopicInput = false;
        private bool _awaitingExitConfirmation = false;

        private bool _inTaskAssistantMode = false; // tracks if we're in Task Assistant mode

        public TaskWindow TaskWindow { get; set; }


        public MainWindow()
        {
            InitializeComponent();

            // ─── Initialise helper classes ──────────────────────────────────────
            voiceGreeting = new VoiceGreeting("audio/greeting.wav", AppendInlineToChat);
            asciiDisplay = new AsciiDisplay(AppendInlineToChat);
            userInteraction = new UserInteraction(AppendInlineToChat);
            memoryManager = new MemoryManager(AppendToChat);

            // Initialize task subsystem
            taskManager = new TaskManager();

            // Create TaskWindow (without showing it)
            taskWindow = new TaskWindow();

            // Create TaskAssistant and pass the TaskWindow
            taskAssistant = new TaskAssistant(taskManager, this, taskWindow);

            // Pass TaskAssistant back to TaskWindow, so it can use it
            taskWindow.SetAssistant(taskAssistant);

            // Sentiment / response system
            sentimentDetection = new SentimentDetection();
            sentimentAnalyzer = new SentimentDetection.SentimentAnalysisDelegate(
                                     sentimentDetection.AnalyzeSentiment);

            responseSystem = new ResponseSystem(
                                sentimentAnalyzer, memoryManager, this,
                                taskManager, taskAssistant);

            // Greet user
            asciiDisplay.ShowHeader();
            voiceGreeting.PlayGreeting();
            PromptForName();
        }

        // ───────────────────────── User-flow helpers ──────────────────────────
        private void PromptForName()
        {
            _awaitingNameInput = true;
            AppendToChat("Please enter your name:");
        }

        private void PromptForFavoriteTopic()
        {
            _awaitingFavoriteTopicInput = true;
            AppendToChat("What's your favorite cybersecurity topic?");
        }

        public void ActivateTaskAssistant()
        {
            _inTaskAssistantMode = true;
            taskAssistant.Start();
        }

        // ───────────────────────── Button click handler ───────────────────────
        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string userMessage = UserInput.Text.Trim();
            if (string.IsNullOrEmpty(userMessage)) return;

            AppendToChat($"{(_userName ?? "User")}: {userMessage}");
            UserInput.Clear();

            // 1. Exit-confirmation branch
            if (_awaitingExitConfirmation)
            {
                HandleExitConfirmation(userMessage);
                return;
            }

            // 2. Name / topic on-boarding flow
            if (_awaitingNameInput || _awaitingFavoriteTopicInput)
            {
                HandleOnboarding(userMessage);
                return;
            }

            // 3. Launch / focus Task Window
            if (userMessage.Equals("task window", StringComparison.OrdinalIgnoreCase))
            {
                OpenOrFocusTaskWindow();
                return;
            }

            // 4. Normal chatbot path  (still available while TaskWindow is open)
            if (userMessage.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                AppendToChat("\nAre you sure you want to exit?\n1. Yes\n2. No\nEnter your choice:");
                _awaitingExitConfirmation = true;
            }
            else
            {
                responseSystem.GetResponse(userMessage);
                AppendToChat("\nAsk me something (or type 'exit' to quit):");
            }

            // 5. Task Assistant mode
            if (userMessage.Equals("task assistant", StringComparison.OrdinalIgnoreCase))
            {
                if (!_inTaskAssistantMode)
                {
                    ActivateTaskAssistant();
                }
                else
                {
                    AppendToChat("You are already in Task Assistant mode.");
                }
            }
        }

        // ───────────────────────── Helper branches ────────────────────────────
        private void HandleExitConfirmation(string input)
        {
            if (input == "1")
            {
                AppendToChat("\nGoodbye! Stay safe online.");
                Application.Current.Shutdown();
            }
            else if (input == "2")
            {
                AppendToChat("\nOkay, let's keep chatting!");
                _awaitingExitConfirmation = false;
            }
            else
            {
                AppendToChat("Please enter 1 to exit or 2 to continue.");
            }
        }

        private void HandleOnboarding(string input)
        {
            if (_awaitingNameInput)
            {
                string validated = userInteraction.AskUserName(input);
                if (validated != null)
                {
                    _userName = validated;
                    memoryManager.SetMemory("username", _userName);
                    userInteraction.DisplayWelcomeMessage(_userName);
                    _awaitingNameInput = false;
                    PromptForFavoriteTopic();
                }
                else
                {
                    AppendToChat("Please enter a valid name to continue.");
                }
                return;
            }

            // awaiting favourite topic
            string topic = userInteraction.AskFavoriteTopic(input);
            if (topic != null)
            {
                _favoriteTopic = topic;
                memoryManager.SetMemory("favoriteTopic", _favoriteTopic);
                _awaitingFavoriteTopicInput = false;
                AppendToChat($"Great, \"{_favoriteTopic}\" noted – ask me anything!");
            }
            else
            {
                AppendToChat("Please enter a valid topic to continue.");
            }
        }

        private void OpenOrFocusTaskWindow()
        {
            if (taskWindow == null || !taskWindow.IsVisible)
            {
                // Create TaskWindow first (no constructor params)
                taskWindow = new TaskWindow();

                // Assign the existing taskAssistant to the window
                taskWindow.SetAssistant(taskAssistant);

                // Subscribe to Closed event to clean up references
                taskWindow.Closed += (_, __) =>
                {
                    taskAssistant.SetOutputCallback(null); // revert output to chat or null
                    taskWindow = null;
                };

                taskWindow.Show();
            }
            else
            {
                taskWindow.Activate();
            }
        }

        // ───────────────────────── Chat append helper ─────────────────────────
        public void AppendToChat(string message)
        {
            Chat.Inlines.Add(new Run(message + "\n")
            {
                Foreground = Brushes.Black,
                FontWeight = FontWeights.Normal
            });
        }

        // For AsciiDisplay
        public void AppendInlineToChat(Inline inline)
        {
            Chat.Inlines.Add(inline);
        }

        public void AppendColorfulMessage(string message)
        {
            string[] words = message.Split(' ');
            var colors = new[] { Brushes.CadetBlue, Brushes.MediumVioletRed, Brushes.OrangeRed, Brushes.SlateBlue, Brushes.ForestGreen, Brushes.IndianRed };
            int colorIndex = 0;

            foreach (string word in words)
            {
                var run = new Run(word + " ")
                {
                    Foreground = colors[colorIndex % colors.Length],
                    FontWeight = FontWeights.SemiBold
                };
                Chat.Inlines.Add(run);
                colorIndex++;
            }

            Chat.Inlines.Add(new LineBreak());
        }
    }
}

/*
 * References:
 * BillWagner ([n.d]) Programming Concepts - C#. https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/. [Accessed 25 March 2025]
 * BillWagner ([n.d]) Exception Handling - C#. https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/exceptions/exception-handling. [Accessed 25 March 2025]
 * BillWagner ([n.d]) Programming Concepts - C#. https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/. [Accessed 25 March 2025]
 * Dotnet-Bot ([n.d]) Console Class (System). https://docs.microsoft.com/en-us/dotnet/api/system.console. [Accessed 27 March 2025]
 * Dotnet-Bot ([n.d]) Dictionary Class (System.Collections.Generic). https://docs.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2. [Accessed 25 March 2025]
 * Dotnet-Bot ([n.d]) SoundPlayer Class (System.Media). https://docs.microsoft.com/en-us/dotnet/api/system.media.soundplayer. [Accessed 27 March 2025]
 * Dotnet-Bot ([n.d]) String Class (System). https://docs.microsoft.com/en-us/dotnet/api/system.string. [Accessed 01 April 2025]
 * Dotnet-Bot ([n.d]) Thread.Sleep method (System.Threading). https://docs.microsoft.com/en-us/dotnet/api/system.threading.thread.sleep. [Accessed 01 April 2025]
 * Pkulikov ([n.d]) $ - string interpolation - format string output - C# reference. https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/tokens/interpolated. [Accessed 01 April 2025]
 * 
 * Dotnet-Bot ([n.d]) Delegates - C#. https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/statements-expressions-operators/delegates. [Accessed 23 May 2025]
 * Dotnet-Bot ([n.d]) Func delegate - C#. https://docs.microsoft.com/en-us/dotnet/api/system.func-2. [Accessed 23 May 2025]
 * Dotnet-Bot ([n.d]) Action delegate - C#. https://docs.microsoft.com/en-us/dotnet/api/system.action-2. [Accessed 23 May 2025]
 * Dotnet-Bot ([n.d]) Predicate delegate - C#. https://docs.microsoft.com/en-us/dotnet/api/system.predicate-1. [Accessed 23 May 2025]
 * Dotnet-Bot ([n.d]) EventHandler delegate - C#. https://docs.microsoft.com/en-us/dotnet/api/system.eventhandler. [Accessed 23 May 2025]
 * 
 * More WPF references:
 * Dotnet-Bot ([n.d]) WPF Overview. https://docs.microsoft.com/en-us/dotnet/desktop/wpf/overview/?view=netdesktop-6. [Accessed 23 June 2025]
 * Dotnet-Bot ([n.d]) XAML Overview. https://docs.microsoft.com/en-us/dotnet/desktop/wpf/getting-started/xaml-overview/?view=netdesktop-6. [Accessed 24 June 2025]
 * Dotnet-Bot ([n.d]) WPF Controls. https://docs.microsoft.com/en-us/dotnet/desktop/wpf/controls/?view=netdesktop-6. [Accessed 24 June 2025]
 * Dotnet-Bot ([n.d]) WPF Layout. https://docs.microsoft.com/en-us/dotnet/desktop/wpf/controls/layout/?view=netdesktop-6. [Accessed 22 June 2025]
 * Dotnet-Bot ([n.d]) WPF Data Binding. https://docs.microsoft.com/en-us/dotnet/desktop/wpf/data/?view=netdesktop-6. [Accessed 24 June 2025]
 * Dotnet-Bot ([n.d]) WPF Styles and Templates. https://docs.microsoft.com/en-us/dotnet/desktop/wpf/styles/?view=netdesktop-6. [Accessed 24 June 2025]
 * Dotnet-Bot ([n.d]) WPF Resources. https://docs.microsoft.com/en-us/dotnet/desktop/wpf/resources/?view=netdesktop-6. [Accessed 21 June 2025]
 * Dotnet-Bot ([n.d]) Text Formatting in WPF. https://docs.microsoft.com/en-us/dotnet/desktop/wpf/advanced/text-formatting-overview/?view=netdesktop-6. [Accessed 24 June 2025]
 * Dotnet-Bot ([n.d]) Inline Elements in WPF. https://docs.microsoft.com/en-us/dotnet/desktop/wpf/advanced/inline-elements-overview/?view=netdesktop-6. [Accessed 24 June 2025]
 * Dotnet-Bot ([n.d]) TextBlock Control in WPF. https://docs.microsoft.com/en-us/dotnet/desktop/wpf/controls/textblock-overview/?view=netdesktop-6. [Accessed 24 June 2025]
 * Dotnet-Bot ([n.d]) InlineUIContainer in WPF. https://docs.microsoft.com/en-us/dotnet/desktop/wpf/controls/inlineuicontainer-overview/?view=netdesktop-6. [Accessed 24 June 2025]
 * Dotnet-Bot ([n.d]) Run Element in WPF. https://docs.microsoft.com/en-us/dotnet/desktop/wpf/controls/run-overview/?view=netdesktop-6. [Accessed 24 June 2025]
 * Dotnet-Bot ([n.d]) WPF Animation Overview. https://docs.microsoft.com/en-us/dotnet/desktop/wpf/graphics-multimedia/animation-overview/?view=netdesktop-6. [Accessed 22 June 2025]
 * Dotnet-Bot ([n.d]) Storyboard in WPF. https://docs.microsoft.com/en-us/dotnet/desktop/wpf/graphics-multimedia/storyboard-overview/?view=netdesktop-6. [Accessed 22 June 2025]
 * Dotnet-Bot ([n.d]) Animation Classes in WPF. https://docs.microsoft.com/en-us/dotnet/desktop/wpf/graphics-multimedia/animation-classes-overview/?view=netdesktop-6. [Accessed 22 June 2025]
 * Dotnet-Bot ([n.d]) Animation Timing in WPF. https://docs.microsoft.com/en-us/dotnet/desktop/wpf/graphics-multimedia/animation-timing-overview/?view=netdesktop-6. [Accessed 22 June 2025]
*/