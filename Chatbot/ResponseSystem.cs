using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        // Method to type out a line character by character with a delay
        private void TypeLine(string line, int delay = 10)
        {
            foreach (char c in line)
            {
                Console.Write(c);
                Thread.Sleep(delay);
            }
            Console.WriteLine();
        }

        // Constructor to initialize the response system with predefined responses and tips
        public ResponseSystem(SentimentDetection.SentimentAnalysisDelegate analyzer, MemoryManager memory)
        {
            inputValidation = new InputValidation();
            random = new Random();
            sentimentAnalyzer = analyzer;
            memoryManager = memory;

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
                        "Need help? Ask me about topics like password safety, phishing, safe browsing, or digital privacy.",
                        "I'm your cybersecurity guide. Ask about scams, phishing, privacy, passwords, or safe browsing.",
                        "Sure! I can provide guidance on cybersecurity topics. Try asking about phishing or safe browsing."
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
                        "Ask me anything about passwords, phishing, privacy, or safe browsing.",
                        "I'm here to guide you through any cybersecurity concern.",
                        "Let me assist you in navigating the world of online security."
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
                    }}
                };
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[Initialization Error] Could not load responses or tips: {ex.Message}");
                Console.ResetColor();
                responses = new Dictionary<string, List<string>>();
                topicTips = new Dictionary<string, List<string>>();
            }
        }

        // Method to get a response based on user input
        public void GetResponse(string userInput)
        {
            try
            {
                string userName = memoryManager.GetMemory("username") ?? "User";
                string favoriteTopic = memoryManager.GetMemory("favoriteTopic") ?? "cybersecurity";

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n---------------------------------------------------");
                TypeLine("    Cybersecurity Assistant - Response System", 20);
                Console.WriteLine("---------------------------------------------------");
                Console.ResetColor();

                string validationResult = inputValidation.ValidateInput(userInput);
                if (validationResult != "I didn’t quite understand that. Could you rephrase your question?")
                {
                    Console.WriteLine(validationResult);
                    return;
                }

                string lowerInput = userInput.ToLower();
                string keyword = FindKeyword(lowerInput);
                string sentiment = sentimentAnalyzer(userInput);

                // Custom check for recalling the favorite topic
                if (lowerInput.Contains("favorite topic") &&
                    (lowerInput.Contains("what") || lowerInput.Contains("remember") || lowerInput.Contains("do you")))
                {
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    TypeLine($"\nOf course I remember, {userName}! You said your favorite topic is {favoriteTopic}.", 15);
                    Console.ResetColor();

                    if (topicTips.ContainsKey(favoriteTopic))
                    {
                        string randomTip = topicTips[favoriteTopic][random.Next(topicTips[favoriteTopic].Count)];
                        TypeLine($"\nHere's something interesting about {favoriteTopic}:\n{randomTip}", 20);
                    }
                    else
                    {
                        TypeLine($"\nI don’t have specific tips on {favoriteTopic} yet, but I’ll try to learn more!", 30);
                    }

                    return; // Exit after handling this custom response
                }

                // Remember favorite topic if mentioned
                foreach (var topic in topicTips.Keys)
                {
                    if (lowerInput.Contains(topic.ToLower()))
                    {
                        memoryManager.SetMemory("favoriteTopic", topic);
                        Console.ForegroundColor = ConsoleColor.Green;
                        TypeLine($"\nThanks for mentioning {topic}, {userName}! Here's what I have about {topic}:", 20);
                        Console.ResetColor();
                        break;
                    }
                }

                favoriteTopic = memoryManager.GetMemory("favoriteTopic") ?? "cybersecurity";

                // MAIN RESPONSES LOGIC
                if (responses.ContainsKey(keyword))
                {
                    string randomResponse = responses[keyword][random.Next(responses[keyword].Count)];
                    string finalResponse = AdjustToneWithSentiment(randomResponse, sentiment, userName);

                    // Add a tip about the favorite topic
                    if (topicTips.ContainsKey(favoriteTopic))
                    {
                        string randomTip = topicTips[favoriteTopic][random.Next(topicTips[favoriteTopic].Count)];
                        finalResponse += $"\n\nHere's some quick insight:\n- {randomTip}";
                    }

                    Console.WriteLine($"\n{finalResponse}");
                }
                else if (!responses.ContainsKey(keyword) && lowerInput.Contains(favoriteTopic.ToLower()))
                {
                    // General message if favorite topic is mentioned but no keyword match
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    TypeLine($"\nYou mentioned your favorite topic: {favoriteTopic}. Here's a helpful tip:", 15);
                    Console.ResetColor();

                    if (topicTips.ContainsKey(favoriteTopic))
                    {
                        string randomTip = topicTips[favoriteTopic][random.Next(topicTips[favoriteTopic].Count)];
                        TypeLine($"\n{randomTip}", 20);
                    }
                    else
                    {
                        TypeLine($"\nI’m glad you're interested in {favoriteTopic}, but I don’t have tips on that yet.", 50);
                    }
                }
                else
                {
                    TypeLine("\nI didn’t quite understand that. Could you rephrase your question?", 25);
                    ShowHint();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error processing the response: {ex.Message}");
                Console.ResetColor();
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
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nHere are some topics you can ask about:\n" +
                               "- 'hello'         : Greetings.\n" +
                               "- 'how are you'   : Ask about my status.\n" +
                               "- 'purpose'       : Ask about my purpose.\n" +
                               "- 'help'          : Ask for general help.\n" +
                               "- 'password'      : Ask about password safety.\n" +
                               "- 'phishing'      : Ask about phishing scams.\n" +
                               "- 'safe browsing' : Ask about safe browsing practices.\n" +
                               "- 'cybersecurity' : Ask about cybersecurity in general.\n" +
                               "- 'scam'          : Ask about scams and how to avoid them.\n" +
                               "- 'privacy'       : Ask about protecting your privacy online.");
            Console.ResetColor();
        }

        // Method to adjust the tone of the response based on sentiment
        private string AdjustToneWithSentiment(string response, string sentiment, string userName)
        {
            return sentiment switch
            {
                "worried" => $"{userName}, it's okay to feel that way. Here's something that might help:\n{response}",
                "frustrated" => $"{userName}, don't worry — cybersecurity can be tricky, but I'm here to help:\n{response}",
                "curious" => $"That's great, {userName}! Let's explore it:\n{response}",
                _ => $"{userName}, {response}"
            };
        }
    }
}