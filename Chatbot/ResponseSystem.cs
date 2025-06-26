using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Chatbot
{
    internal class ResponseSystem
    {
        private Dictionary<string, List<string>> responses;
        private InputValidation inputValidation;
        private Random random;
        private SentimentDetection.SentimentAnalysisDelegate sentimentAnalyzer; // delegate
        private MemoryManager memoryManager;
        private Dictionary<string, List<string>> topicTips;
        private TaskManager taskManager;

        private MainWindow mainWindow; // Reference to MainWindow for UI updates

        private readonly TaskAssistant taskAssistant;
        private bool taskAssistantMode = false;

        private List<string> taskKeywords = new()
        {
            "remind",
            "reminder",
            "task",
            "tasks",
            "set up",
            "add task",
            "create task",
            "new task",
            "schedule",
            "note to self",
            "to-do",
            "todo",
            "task assistant",
            "assistant",
            "organize",
            "remember to",
            "help me manage",
            "manage my tasks",
            "plan my day",
            "task list",
            "keep track"
        };

        private List<string> quizKeywords = new()
        {
            "quiz",
            "game",
            "test my knowledge",
            "start a quiz",
            "cybersecurity quiz",
            "ask me questions",
            "i want to take a quiz",
            "play a game",
            "give me a test",
            "let's do a quiz",
            "challenge me",
            "test me",
            "ask me something",
            "run quiz",
            "start test",
            "launch quiz"
        };


        public TaskWindow TaskWindow { get; set; }

        // Constructor to initialize the response system with predefined responses and tips
        public ResponseSystem(SentimentDetection.SentimentAnalysisDelegate analyzer, MemoryManager memory, MainWindow window, TaskManager taskManager, TaskAssistant assistant)
        {
            inputValidation = new InputValidation();
            random = new Random();
            sentimentAnalyzer = analyzer;
            memoryManager = memory;
            this.mainWindow = window;
            this.taskManager = taskManager;
            this.taskAssistant = assistant;

            // Subscribe once to handle validation messages globally
            inputValidation.OnValidationResult += (message) =>
            {
                if (!string.IsNullOrEmpty(message))
                {
                    mainWindow.AppendColorfulMessage(message);
                }
            };

            try
            {

                responses = new Dictionary<string, List<string>>()
                {
                    { "how are you", new List<string> {
                        "I'm operating at full capacity, ready to chat about cybersecurity!",
                        "All systems are secure and optimized. How can I assist you today?",
                        "I’m functioning flawlessly. Let’s secure your digital world!"
                    }},
                    { "hello", new List<string> {
                        "Hello there! Ready to dive into the world of cybersecurity?",
                        "Hi! Ask me anything about staying safe online.",
                        "Greetings! I'm your cybersecurity companion — let's chat.",
                        "Hey! Need help with digital safety or have questions on cybersecurity?"
                    }},
                    { "purpose", new List<string> {
                        "I'm here to help you learn about cybersecurity and stay safe online.",
                        "My mission is to provide tips, advice, and insights to help protect your digital presence.",
                        "I exist to make cybersecurity simple and accessible for everyone."
                    }},
                    { "help", new List<string> {
                        "Need help? You can ask me about passwords, phishing, scams, digital privacy, VPNs, firewalls, encryption, and more.",
                        "I'm here to guide you through cybersecurity topics — try asking about phishing, safe browsing, ransomware, or password security.",
                        "Absolutely! I can help with anything from social engineering and malware to VPNs, MFA, and secure password habits.",
                        "Ask me about protecting your data, recognizing phishing attempts, using VPNs, or securing your online accounts.",
                        "Sure thing! Whether it’s about digital hygiene, two-factor authentication, or email scams — I’ve got you covered."
                    }},
                    { "password", new List<string> {
                        "Password Safety Tips:\n- Use at least 12 characters with a mix of letters, numbers, and symbols.\n- Avoid using common words or repeated patterns.\n- Change passwords regularly.",
                        "A strong password is your first defense:\n- Use unique passwords for every account.\n- Never reuse passwords across platforms.\n- Consider a password manager for added safety.",
                        "Password Best Practices:\n- Avoid personal info like birthdays.\n- Enable two-factor authentication when possible.\n- Use passphrases that are hard to guess but easy to remember."
                    }},
                    { "phishing", new List<string> {
                        "Phishing Awareness:\n- Don’t trust urgent emails asking for info.\n- Check sender addresses carefully.\n- Hover over links to preview their destination.",
                        "Phishing Prevention:\n- Avoid clicking unknown links or downloading attachments.\n- Legit companies won't ask for personal info via email.\n- Report phishing emails to your provider.",
                        "Avoid Phishing Scams:\n- Phishing tries to trick you into giving away data.\n- If it feels suspicious, verify it through official channels.\n- Use anti-phishing browser extensions."
                    }},
                    { "safe browsing", new List<string> {
                        "Safe Browsing Tips:\n- Only visit secure websites using HTTPS.\n- Never download files from untrusted sources.\n- Regularly clear cookies and browser history.",
                        "Stay Safe While Browsing:\n- Keep your browser updated.\n- Avoid clicking ads that seem too good to be true.\n- Don't enter private data on unverified websites.",
                        "Internet Safety Advice:\n- Use antivirus and browser security tools.\n- Log out after accessing sensitive accounts on shared devices.\n- Watch for fake login pages."
                    }},
                    { "cybersecurity", new List<string> {
                        "Cybersecurity Overview:\n- It's about protecting data, devices, and networks from attacks.\n- Stay secure by using strong passwords and updating software.\n- Be cautious of social engineering tactics.",
                        "What is Cybersecurity?\n- It involves tools and practices to protect digital systems.\n- Threats include malware, phishing, and ransomware.\n- Awareness is your best defense.",
                        "Cybersecurity Basics:\n- Backup your data regularly.\n- Use firewalls and secure Wi-Fi.\n- Educate yourself about common threats to stay safe."
                    }},
                    { "cyber-security", new List<string> {
                        "Cybersecurity Overview:\n- It's about protecting data, devices, and networks from attacks.\n- Stay secure by using strong passwords and updating software.\n- Be cautious of social engineering tactics.",
                        "What is Cybersecurity?\n- It involves tools and practices to protect digital systems.\n- Threats include malware, phishing, and ransomware.\n- Awareness is your best defense.",
                        "Cybersecurity Basics:\n- Backup your data regularly.\n- Use firewalls and secure Wi-Fi.\n- Educate yourself about common threats to stay safe."
                    }},
                    { "scam", new List<string> {
                        "Scam Awareness:\n- Scammers often use urgency or rewards to trick you.\n- Don’t share sensitive info without verifying the source.\n- Look out for poor grammar or strange payment methods.",
                        "Avoiding Scams:\n- If something sounds too good to be true, it probably is.\n- Never send money or info without double-checking.\n- Use caller ID and spam filters to block scammers.",
                        "Spotting Scams:\n- Scams often come through email, text, or calls.\n- Don’t click on unknown links or answer questions from strangers.\n- Report scams to your local cybercrime authority."
                    }},
                    { "privacy", new List<string> {
                        "Privacy Tips:\n- Limit what you share on social media.\n- Adjust privacy settings on apps and browsers.\n- Use VPNs when browsing on public networks.",
                        "Protecting Your Privacy:\n- Think twice before sharing personal info.\n- Use encrypted apps like Signal or ProtonMail.\n- Remove unnecessary app permissions.",
                        "Online Privacy Practices:\n- Avoid posting your location in real-time.\n- Review account settings regularly.\n- Secure your devices with passcodes or biometrics."
                    }},
                    { "vpn", new List<string> {
                        "What is a VPN?\n- VPN stands for Virtual Private Network.\n- It encrypts your connection, making it private and secure.",
                        "VPN Benefits:\n- Protects your data on public Wi-Fi.\n- Hides your IP address and location.\n- Lets you browse safely, even abroad.",
                        "Using VPNs:\n- Use trusted providers (avoid free VPNs).\n- Turn on your VPN before entering sensitive info.\n- Combine VPN use with other good habits like strong passwords."
                    }},
                    { "firewall", new List<string> {
                        "What is a Firewall?\n- A firewall blocks unauthorized access to or from a network.\n- It acts as a barrier between trusted and untrusted systems.",
                        "Types of Firewalls:\n- Software firewalls (installed on a device).\n- Hardware firewalls (protect whole networks).\n- Cloud firewalls (protect cloud services).",
                        "Firewall Tips:\n- Keep it turned on.\n- Update regularly to block new threats.\n- Use in combination with antivirus software."
                    }},

                    { "malware", new List<string> {
                        "What is Malware?\n- Malware is malicious software like viruses, spyware, or ransomware.\n- It can steal, damage, or lock your data.",
                        "Preventing Malware:\n- Install antivirus and keep it updated.\n- Don’t open unknown email attachments.\n- Avoid downloading cracked software or files from shady sites.",
                        "Signs of Malware:\n- Slow performance or crashes.\n- Unexpected pop-ups.\n- Programs installing themselves."
                    }},

                    { "mfa", new List<string> {
                        "What is MFA?\n- Multi-Factor Authentication adds an extra layer of login security.\n- Combines something you know (password) with something you have (e.g., phone).",
                        "Why Use MFA?\n- Even if your password is leaked, attackers can’t access your account.\n- It protects against phishing and brute-force attacks.",
                        "MFA Tips:\n- Use app-based codes (like Google Authenticator) instead of SMS.\n- Enable MFA on all important accounts (email, banking, etc.)."
                    }},

                    { "encryption", new List<string> {
                        "What is Encryption?\n- Encryption scrambles your data so only authorized users can read it.",
                        "Types of Encryption:\n- Symmetric (same key to encrypt/decrypt).\n- Asymmetric (public/private key pairs).",
                        "Why It Matters:\n- Encrypt sensitive files.\n- Use encrypted messaging apps.\n- Ensure websites use HTTPS."
                    }}
                };

                topicTips = new Dictionary<string, List<string>>()
                {
                    { "how are you", new List<string> {
                        "I'm always ready to assist you with cybersecurity questions.",
                        "Feeling secure and operational. How can I help?",
                        "Running smoothly — let's talk about keeping your data safe."
                    }},
                    { "purpose", new List<string> {
                        "I aim to make cybersecurity easy and accessible for everyone.",
                        "My purpose is to protect your digital world through knowledge.",
                        "Helping you stay safe online is my primary goal."
                    }},
                    { "help", new List<string> {
                        "Ask me anything about passwords, phishing, VPNs, malware, or online safety.",
                        "I can guide you through cybersecurity basics like encryption, safe browsing, and digital privacy.",
                        "Need a hand? I’m here to help you stay secure — from scams to secure networks."
                    }},
                    { "password", new List<string> {
                        "Use long, complex passwords with a mix of characters.",
                        "Never reuse passwords across different sites.",
                        "Consider using a password manager for stronger security."
                    }},
                    { "phishing", new List<string> {
                        "Always verify the sender's address before clicking links.",
                        "Be cautious of urgent or threatening email language.",
                        "Avoid downloading attachments from unknown sources."
                    }},
                    { "safe browsing", new List<string> {
                        "Stick to websites using HTTPS to keep your data secure.",
                        "Keep your browser and plugins up to date.",
                        "Avoid clicking on suspicious ads or pop-ups."
                    }},
                    { "cybersecurity", new List<string> {
                        "Regularly update your software to fix security vulnerabilities.",
                        "Use strong, unique passwords and enable two-factor authentication.",
                        "Be aware of social engineering tactics like phishing."
                    }},
                    { "cyber-security", new List<string> {
                        "Protect your devices with firewalls and antivirus software.",
                        "Backup important data regularly.",
                        "Educate yourself on emerging cyber threats."
                    }},
                    { "scam", new List<string> {
                        "Don’t share personal info with unknown callers or emails.",
                        "Verify offers that seem too good to be true.",
                        "Use spam filters to reduce scam messages."
                    }},
                    { "privacy", new List<string> {
                        "Limit sharing personal details on social media.",
                        "Use encrypted communication apps.",
                        "Check app permissions regularly."
                    }},
                    { "vpn", new List<string> {
                        "A VPN encrypts your internet connection for privacy.",
                        "Use a reputable VPN service to protect your data on public Wi-Fi.",
                        "VPNs can help you access region-restricted content securely."
                    }},
                    { "firewall", new List<string> {
                        "A firewall helps block unauthorized access to your network.",
                        "Keep your firewall enabled to protect against threats.",
                        "Regularly update your firewall settings for optimal security."
                    }},
                    { "malware", new List<string> {
                        "Install antivirus software to detect and remove malware.",
                        "Be cautious of downloading files from untrusted sources.",
                        "Regularly scan your devices for malware infections."
                    }},
                    { "mfa", new List<string> {
                        "Enable Multi-Factor Authentication for added security.",
                        "MFA requires more than just a password to access accounts.",
                        "Use app-based MFA for better security than SMS codes."
                    }},
                    { "encryption", new List<string> {
                        "Encrypt sensitive files to protect them from unauthorized access.",
                        "Use encrypted messaging apps for secure communication.",
                        "Ensure websites use HTTPS for secure data transmission."
                    }}
                };
            }
            catch (Exception ex)
            {
                mainWindow.AppendToChat($"Error initializing responses: {ex.Message}");
                responses = new Dictionary<string, List<string>>();
                topicTips = new Dictionary<string, List<string>>();
            }
        }

        // Method to get a response based on user input
        public void GetResponse(string userInput)
        {
            try
            {
                string lowerInput = userInput.ToLower().Trim();
                string sentiment = sentimentAnalyzer(userInput);
                string keyword = FindKeyword(lowerInput);

                // Validate Input (only check return to decide if continue)
                string validationResult = inputValidation.ValidateInput(userInput);
                if (!string.IsNullOrEmpty(validationResult))
                {
                    // Message already handled by event subscription — just stop here
                    return;
                }

                string userName = memoryManager.GetMemory("username") ?? "User";
                string favoriteTopic = memoryManager.GetMemory("favoriteTopic") ?? "cybersecurity";

                // Task Assistant Trigger
                if (taskKeywords.Any(k => lowerInput.Contains(k)))
                {
                    mainWindow.AppendColorfulMessage("Got it! Opening the Task Assistant for you...");

                    if (mainWindow.taskWindow == null || !mainWindow.taskWindow.IsVisible)
                    {
                        mainWindow.taskWindow = new TaskWindow();
                        mainWindow.taskWindow.SetAssistant(mainWindow.taskAssistant);
                        mainWindow.taskWindow.Show();
                    }
                    else
                    {
                        mainWindow.taskWindow.Activate();
                    }
                    return;
                }

                // Quiz Trigger
                if (quizKeywords.Any(k => lowerInput.Contains(k)))
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        QuizWindow quizWindow = new QuizWindow(taskAssistant);
                        quizWindow.Owner = Application.Current.MainWindow;
                        quizWindow.ShowDialog();
                    });
                    mainWindow.AppendColorfulMessage("🎯 Quiz finished! Let me know if you want to play again.");
                    return;
                }

                // Task Assistant Active Mode
                if (taskAssistantMode)
                {
                    taskAssistant.HandleInput(userInput);
                    if (taskAssistant.ExitRequested)
                        taskAssistantMode = false;
                    return;
                }

                // Favorite Topic Recall
                bool askedAboutFavorite = lowerInput.Contains("favorite topic") &&
                                          (lowerInput.Contains("what") || lowerInput.Contains("remember") ||
                                           lowerInput.Contains("tell me") || lowerInput.Contains("about") || lowerInput.Contains("do you"));

                if (askedAboutFavorite)
                {
                    RespondWithFavoriteTopic(userName, favoriteTopic);
                    // Override keyword to favorite topic (using flexible match)
                    keyword = FindMatchingTopicKey(favoriteTopic) ?? favoriteTopic.ToLower();
                }

                // Remember Favorite Topic Update
                if (lowerInput.Contains("like") || lowerInput.Contains("interested in") || lowerInput.Contains("my favorite topic is"))
                {
                    foreach (var topic in topicTips.Keys)
                    {
                        if (lowerInput.Contains(topic.ToLower()))
                        {
                            memoryManager.SetMemory("favoriteTopic", topic);

                            mainWindow.AppendColorfulMessage($"\n📌 Got it, {userName}! I've updated your favorite topic to \"{topic}\".");

                            if (topicTips[topic].Count > 0)
                            {
                                string tip = topicTips[topic][random.Next(topicTips[topic].Count)];
                                mainWindow.AppendColorfulMessage($"\n💡 Here's something useful about {topic}:\n{tip}");
                            }
                            else
                            {
                                mainWindow.AppendColorfulMessage($"\nI’ll gather more info about \"{topic}\" as we go.");
                            }
                            break;
                        }
                    }
                }

                // Refresh favoriteTopic after possible update
                favoriteTopic = memoryManager.GetMemory("favoriteTopic") ?? "cybersecurity";

                // Use favorite topic as fallback keyword if necessary (with flexible matching)
                if (!responses.ContainsKey(keyword) && lowerInput.Contains(favoriteTopic.ToLower()))
                {
                    keyword = FindMatchingTopicKey(favoriteTopic) ?? favoriteTopic.ToLower();
                }

                // Response Lookup with flexible matching
                var matchedKeyword = FindMatchingTopicKey(keyword) ?? keyword;

                if (responses.ContainsKey(matchedKeyword))
                {
                    string randomResponse = responses[matchedKeyword][random.Next(responses[matchedKeyword].Count)];
                    string finalResponse = AdjustToneWithSentiment(randomResponse, sentiment, userName);

                    var matchedTopicKey = FindMatchingTopicKey(favoriteTopic);
                    if (matchedTopicKey != null && topicTips.TryGetValue(matchedTopicKey, out var tips) && tips.Count > 0)
                    {
                        string tip = tips[random.Next(tips.Count)];
                        finalResponse += $"\n\n💡 Quick Tip on {matchedTopicKey}:\n- {tip}";
                    }

                    mainWindow.AppendColorfulMessage($"\n{finalResponse}");
                }
                else if (lowerInput.Contains(favoriteTopic.ToLower()))
                {
                    HandleUnknownInput(favoriteTopic);
                }
                else
                {
                    mainWindow.AppendColorfulMessage("\n🤔 I didn’t quite catch that. Could you rephrase or ask differently?");
                    ShowHint();
                }
            }
            catch (Exception ex)
            {
                mainWindow.AppendToChat($"❌ Error processing the response: {ex.Message}");
            }
        }


        // Method to find the keyword in user input
        private string FindKeyword(string input)
        {
            var keys = new List<string>(responses.Keys);
            foreach (var key in keys)
            {
                if (input.Contains(key.ToLower()))
                    return key;
            }
            return "unknown";
        }

        // Method to show hints for user input
        private void ShowHint()
        {
            mainWindow.AppendColorfulMessage(
                "\n🧠 Here are some topics you can ask me about:\n\n" +

                "💬 General:\n" +
                "👋  hello          – Greet me.\n" +
                "😊  how are you    – Check how I'm doing.\n" +
                "🎯  purpose        – Learn my purpose.\n" +
                "🆘  help           – Get general assistance.\n" +
                "📋  tasks          – See task assistant features.\n\n" +

                "🔒 Security & Privacy:\n" +
                "🔐  password       – Tips on strong passwords.\n" +
                "🎣  phishing       – Avoid phishing scams.\n" +
                "🕵️  privacy        – Protect your personal info.\n" +
                "🌐  safe browsing  – Browse safely online.\n" +
                "🚫  scam           – Identify online scams.\n" +
                "🛡️  cybersecurity  – General cybersecurity advice.\n" +
                "🧩  quiz           – Take a fun cybersecurity quiz!\n\n" +

                "🛠️ Advanced Topics:\n" +
                "🛡️  firewall       – Learn about firewalls.\n" +
                "📶  vpn            – Understand VPN benefits.\n" +
                "🦠  malware        – Know about malware threats.\n" +
                "🔑  mfa            – Multi-factor authentication.\n" +
                "🔏  encryption     – Protect data with encryption.\n"
            );
        }


        // Method to adjust the tone of the response based on sentiment
        private string AdjustToneWithSentiment(string response, string sentiment, string userName)
        {
            return sentiment switch
            {
                "worried" => $"{userName}, it’s completely okay to feel worried. Here’s something that might ease your concerns:\n{response}",
                "frustrated" => $"{userName}, I understand cybersecurity can be challenging, but I’m here to guide you every step of the way:\n{response}",
                "curious" => $"Great question, {userName}! Let’s explore that together:\n{response}",
                "happy" => $"I’m happy to hear that, {userName}! Here’s some info to keep the positive momentum going:\n{response}",
                "neutral" => $"{userName}, thanks for sharing. Here’s some useful info for you:\n{response}",
                _ => $"{userName}, {response}"
            };
        }

        // Method to handle task assistant trigger
        private bool HandleTaskAssistantTrigger(string lowerInput)
        {
            if (taskKeywords.Any(k => lowerInput.Contains(k)))
            {
                mainWindow.AppendColorfulMessage("Got it! Opening the Task Assistant for you...");
                if (mainWindow.taskWindow == null || !mainWindow.taskWindow.IsVisible)
                {
                    mainWindow.taskWindow = new TaskWindow();
                    mainWindow.taskWindow.SetAssistant(mainWindow.taskAssistant);
                    mainWindow.taskWindow.Show();
                }
                else
                {
                    mainWindow.taskWindow.Activate();
                }
                return true;
            }
            return false;
        }

        // Method to handle quiz trigger
        private bool HandleQuizTrigger(string lowerInput)
        {
            if (quizKeywords.Any(k => lowerInput.Contains(k)))
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    QuizWindow quizWindow = new QuizWindow(taskAssistant);
                    quizWindow.Owner = Application.Current.MainWindow;
                    quizWindow.ShowDialog();
                });
                mainWindow.AppendColorfulMessage("🎯 Quiz finished! Let me know if you want to play again.");
                return true;
            }
            return false;
        }

        // Method to handle task assistant mode
        private bool HandleTaskAssistantMode(string userInput)
        {
            if (taskAssistantMode)
            {
                taskAssistant.HandleInput(userInput);
                if (taskAssistant.ExitRequested)
                    taskAssistantMode = false;
                return true;
            }
            return false;
        }

        // Method to check if the input is asking about the user's favorite topic
        private bool IsFavoriteTopicRecall(string input)
        {
            return input.Contains("favorite topic") &&
                   (input.Contains("what") || input.Contains("remember") || input.Contains("tell me") || input.Contains("about") || input.Contains("do you"));
        }

        // Method to respond with the user's favorite topic and provide a tip if available
        private void RespondWithFavoriteTopic(string userName, string favoriteTopic)
        {
            mainWindow.AppendColorfulMessage($"\n🧠 Of course I remember, {userName}! Your favorite topic is \"{favoriteTopic}\".");

            var matchedKey = FindMatchingTopicKey(favoriteTopic);
            if (matchedKey != null && topicTips.TryGetValue(matchedKey, out var tips) && tips.Count > 0)
            {
                string tip = tips[random.Next(tips.Count)];
                mainWindow.AppendColorfulMessage($"\n💡 Here's a quick tip on {matchedKey}:\n{tip}");
            }
            else
            {
                mainWindow.AppendColorfulMessage($"\n🤔 I don’t have tips on \"{favoriteTopic}\" yet — but I’ll keep learning.");
            }
        }

        // Method to update the user's favorite topic based on their input
        private void UpdateFavoriteTopic(string input, string userName)
        {
            if (input.Contains("like") || input.Contains("interested in") || input.Contains("my favorite topic is"))
            {
                foreach (var topic in topicTips.Keys)
                {
                    if (input.Contains(topic.ToLower()))
                    {
                        memoryManager.SetMemory("favoriteTopic", topic);
                        mainWindow.AppendColorfulMessage($"\n📌 Got it, {userName}! I've updated your favorite topic to \"{topic}\".");

                        if (topicTips[topic].Count > 0)
                        {
                            string tip = topicTips[topic][random.Next(topicTips[topic].Count)];
                            mainWindow.AppendColorfulMessage($"\n💡 Here's something useful about {topic}:\n{tip}");
                        }
                        else
                        {
                            mainWindow.AppendColorfulMessage($"\nI’ll gather more info about \"{topic}\" as we go.");
                        }
                        break;
                    }
                }
            }
        }

        // Method to handle "Tell me more" requests
        private void HandleTellMeMore(string userName)
        {
            string lastKeyword = memoryManager.GetMemory("lastKeyword");
            if (!string.IsNullOrWhiteSpace(lastKeyword) && responses.ContainsKey(lastKeyword))
            {
                var moreTips = responses[lastKeyword];
                string extra = moreTips[random.Next(moreTips.Count)];
                mainWindow.AppendColorfulMessage($"\n📚 Here's more about \"{lastKeyword}\", {userName}:\n{extra}");
            }
            else
            {
                mainWindow.AppendColorfulMessage("🤷 Sorry, I’m not sure what to tell you more about. Ask me a topic first!");
            }
        }

        // Method to respond with a keyword and sentiment
        private void RespondWithKeyword(string keyword, string sentiment, string userName, string favoriteTopic)
        {
            var matchedKey = FindMatchingTopicKey(keyword) ?? keyword;

            if (responses.TryGetValue(matchedKey, out var responseList))
            {
                string response = responseList[random.Next(responseList.Count)];
                string final = AdjustToneWithSentiment(response, sentiment, userName);

                var matchedTopicKey = FindMatchingTopicKey(favoriteTopic);
                if (matchedTopicKey != null && topicTips.TryGetValue(matchedTopicKey, out var tips) && tips.Count > 0)
                {
                    string tip = tips[random.Next(tips.Count)];
                    final += $"\n\n💡 Quick Tip on {matchedTopicKey}:\n- {tip}";
                }

                mainWindow.AppendColorfulMessage($"\n{final}");
            }
            else
            {
                // fallback unknown input handler
                HandleUnknownInput(favoriteTopic);
            }
        }

        // Method to handle unknown input gracefully
        private void HandleUnknownInput(string favoriteTopic)
        {
            var matchedKey = FindMatchingTopicKey(favoriteTopic);
            if (matchedKey != null && topicTips.TryGetValue(matchedKey, out var tips) && tips.Count > 0)
            {
                string tip = tips[random.Next(tips.Count)];
                mainWindow.AppendColorfulMessage($"\n🔍 You mentioned \"{matchedKey}\"—here's something useful:\n{tip}");
            }
            else
            {
                mainWindow.AppendColorfulMessage("\n🤔 I didn’t quite catch that. Could you rephrase or ask differently?");
                ShowHint();
            }
        }

        /// <summary>
        /// Finds the first key in topicTips or responses dictionaries that contains or is contained by the input topic (case-insensitive).
        /// This helps match singular/plural or partial forms like "password" and "passwords".
        /// </summary>
        private string? FindMatchingTopicKey(string topic)
        {
            if (string.IsNullOrWhiteSpace(topic)) return null;

            topic = topic.ToLower();

            // Try topicTips keys first
            var matchedTopic = topicTips.Keys
                .FirstOrDefault(key => key.ToLower().Contains(topic) || topic.Contains(key.ToLower()));

            if (matchedTopic != null)
                return matchedTopic;

            // If not found, try responses keys as fallback
            var matchedResponse = responses.Keys
                .FirstOrDefault(key => key.ToLower().Contains(topic) || topic.Contains(key.ToLower()));

            return matchedResponse;
        }
    }
}