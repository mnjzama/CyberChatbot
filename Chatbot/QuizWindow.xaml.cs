using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Chatbot
{
    /// <summary>
    /// Interaction logic for QuizWindow.xaml
    /// </summary>
    public partial class QuizWindow : Window
    {
        private List<QuizQuestion> questions;
        private int currentQuestionIndex = 0;
        private int score = 0;
        private int previousScore = -1; // -1 means no previous quiz

        private TaskAssistant taskAssistant;

        public QuizWindow(TaskAssistant assistant)
        {
            InitializeComponent();
            taskAssistant = assistant;

            // Now this works:
            taskAssistant?.LogQuizStarted();

            // Play the Fade-In animation for the quiz heading
            var fadeInHeadingAnimation = (Storyboard)FindResource("FadeInHeadingAnimation");
            fadeInHeadingAnimation.Begin();

            // Play the Slide-In animation for the quiz chat area
            var slideInAnimation = (Storyboard)FindResource("SlideInAnimation");
            slideInAnimation.Begin();

            // Play the Fade-In animation for the submit button
            var fadeInButtonAnimation = (Storyboard)FindResource("FadeInButtonAnimation");
            fadeInButtonAnimation.Begin();

            // Start spinning animations on both Ellipses
            var spinAnimation = (Storyboard)FindResource("SpinAnimation");
            spinAnimation.Begin(LeftSpinner, true);
            spinAnimation.Begin(RightSpinner, true);

            LoadQuestions();
            DisplayQuestion();
        }

        private void LoadQuestions()
        {
            var questionPool = new List<QuizQuestion>
            {
                new QuizQuestion { Question = "What does MFA stand for?", Options = new[] { "A. Multi-Factor Authentication", "B. Manual Firewall Access", "C. Malware Filtering Algorithm" }, CorrectAnswer = "A", Feedback = "Multi-Factor Authentication adds an extra layer of security." },
                new QuizQuestion { Question = "True or False: A strong password contains symbols, numbers, and both uppercase and lowercase letters.", CorrectAnswer = "True", Feedback = "Strong passwords are harder to guess." },
                new QuizQuestion { Question = "Which of the following is a form of phishing?", Options = new[] { "A. Sending malware through USB", "B. Fake login emails", "C. Brute force attack" }, CorrectAnswer = "B", Feedback = "Phishing uses fake emails to steal credentials." },
                new QuizQuestion { Question = "True or False: Public Wi-Fi is always safe if it doesn't ask for a password.", CorrectAnswer = "False", Feedback = "Public Wi-Fi is risky without encryption." },
                new QuizQuestion { Question = "What does VPN stand for?", Options = new[] { "A. Virtual Private Network", "B. Verified Protection Network", "C. Virus Prevention Node" }, CorrectAnswer = "A", Feedback = "VPN encrypts your internet traffic." },
                new QuizQuestion { Question = "True or False: Antivirus software can detect all cyber threats.", CorrectAnswer = "False", Feedback = "No software can detect everything." },
                new QuizQuestion { Question = "Which is a secure way to store passwords?", Options = new[] { "A. In a text file", "B. In a password manager", "C. In your email drafts" }, CorrectAnswer = "B", Feedback = "Password managers encrypt your passwords securely." },
                new QuizQuestion { Question = "True or False: HTTPS websites are more secure than HTTP.", CorrectAnswer = "True", Feedback = "The 'S' stands for secure." },
                new QuizQuestion { Question = "Which of the following is a sign of a phishing website?", Options = new[] { "A. HTTPS in the address", "B. Misspelled domain name", "C. Professional layout" }, CorrectAnswer = "B", Feedback = "Phishing sites often imitate real sites with slight typos." },
                new QuizQuestion { Question = "True or False: It's safe to reuse the same password across accounts.", CorrectAnswer = "False", Feedback = "Reusing passwords makes all your accounts vulnerable." },
                new QuizQuestion { Question = "What is a firewall used for?", Options = new[] { "A. To cook data", "B. To block unauthorized access", "C. To speed up your internet" }, CorrectAnswer = "B", Feedback = "A firewall blocks unauthorized access to or from a private network." },
                new QuizQuestion { Question = "Which of the following is an example of two-factor authentication?", Options = new[] { "A. Username and password", "B. Password and OTP sent to phone", "C. Security question" }, CorrectAnswer = "B", Feedback = "Two-factor authentication uses something you know and something you have." },
                new QuizQuestion { Question = "What is ransomware?", Options = new[] { "A. Free software", "B. A type of security software", "C. Malware that demands payment" }, CorrectAnswer = "C", Feedback = "Ransomware encrypts your files and demands payment." },
                new QuizQuestion { Question = "True or False: Social engineering relies on human interaction.", CorrectAnswer = "True", Feedback = "Social engineering manipulates people into giving up confidential info." },
                new QuizQuestion { Question = "What does 'phishing' typically target?", Options = new[] { "A. Passwords", "B. Hardware", "C. Wi-Fi signal" }, CorrectAnswer = "A", Feedback = "Phishing scams try to steal login credentials or personal data." },
                new QuizQuestion { Question = "What is the best response to a suspicious email?", Options = new[] { "A. Click the link to see what it is", "B. Delete it", "C. Forward it to friends" }, CorrectAnswer = "B", Feedback = "Deleting suspicious emails helps prevent phishing." },
                new QuizQuestion { Question = "True or False: It's okay to share your work computer password with a trusted coworker.", CorrectAnswer = "False", Feedback = "Passwords should never be shared." },
                new QuizQuestion { Question = "What is encryption?", Options = new[] { "A. Making files smaller", "B. Scrambling data so only authorized users can read it", "C. Deleting old data" }, CorrectAnswer = "B", Feedback = "Encryption protects data by making it unreadable to unauthorized users." },
                new QuizQuestion { Question = "Which password is strongest?", Options = new[] { "A. Password123", "B. Welcome2024!", "C. gX@7!qZ%9" }, CorrectAnswer = "C", Feedback = "The strongest passwords are long and random." },
                new QuizQuestion { Question = "What is 'social engineering' in cybersecurity?", Options = new[] { "A. Building social networks", "B. Manipulating people to give confidential info", "C. Engineering software updates" }, CorrectAnswer = "B", Feedback = "Social engineering tricks people into revealing sensitive information." },
                new QuizQuestion { Question = "True or False: Using public USB charging stations is completely safe.", CorrectAnswer = "False", Feedback = "Public USB stations can be compromised to steal data or install malware." },
                new QuizQuestion { Question = "Which of these is a strong sign of a secure website?", Options = new[] { "A. A padlock icon in the address bar", "B. A flashy homepage", "C. Many pop-ups" }, CorrectAnswer = "A", Feedback = "A padlock indicates the site uses encryption (HTTPS)." },
                new QuizQuestion { Question = "What should you do if you receive an unexpected attachment in an email?", Options = new[] { "A. Open it immediately", "B. Verify the sender before opening", "C. Forward it to friends" }, CorrectAnswer = "B", Feedback = "Always verify unknown attachments to avoid malware." },
                new QuizQuestion { Question = "True or False: Biometric authentication (like fingerprints) can be easily copied.", CorrectAnswer = "False", Feedback = "Biometric data is unique and harder to fake than passwords." },
                new QuizQuestion { Question = "What does 'zero-day vulnerability' mean?", Options = new[] { "A. A software flaw unknown to the vendor", "B. A security update released on the same day", "C. A hacking tool" }, CorrectAnswer = "A", Feedback = "Zero-day vulnerabilities are unknown software flaws attackers can exploit." },
                new QuizQuestion { Question = "Which practice helps protect your online accounts?", Options = new[] { "A. Using the same password everywhere", "B. Enabling two-factor authentication", "C. Writing passwords on paper" }, CorrectAnswer = "B", Feedback = "Two-factor authentication adds an important security layer." },
                new QuizQuestion { Question = "True or False: Antivirus software should be your only defense against cyber attacks.", CorrectAnswer = "False", Feedback = "Layered security measures are best—antivirus alone is not enough." },
                new QuizQuestion { Question = "What is a 'botnet'?", Options = new[] { "A. A network of infected computers controlled by attackers", "B. A cybersecurity team", "C. A firewall type" }, CorrectAnswer = "A", Feedback = "Botnets are networks of compromised devices used for attacks." },
                new QuizQuestion { Question = "Why is public Wi-Fi risky for sensitive activities?", Options = new[] { "A. It’s slow", "B. Traffic can be intercepted easily", "C. It’s free" }, CorrectAnswer = "B", Feedback = "Public Wi-Fi often lacks encryption, risking data interception." },
                new QuizQuestion { Question = "True or False: Software updates can fix security vulnerabilities.", CorrectAnswer = "True", Feedback = "Always update software to stay protected." }
            };

            // Randomly shuffle and select 10 questions
            var rnd = new Random();
            questions = questionPool.OrderBy(q => rnd.Next()).Take(10).ToList();
        }


        // Define colors for questions and options
        private readonly SolidColorBrush[] questionColors = new[]
        {
            Brushes.MediumPurple,
            Brushes.Teal,
            Brushes.IndianRed,
            Brushes.ForestGreen,
            Brushes.DarkOrange,
            Brushes.SteelBlue
        };

        // Define colors for options
        private readonly SolidColorBrush[] optionColors = new[]
        {
            Brushes.DarkCyan,
            Brushes.OrangeRed,
            Brushes.MediumSeaGreen,
            Brushes.SlateBlue
        };

        // Display the current question and options
        private void DisplayQuestion()
        {
            if (currentQuestionIndex < questions.Count)
            {
                var q = questions[currentQuestionIndex];

                // Cycle through a list of colors
                var questionColor = questionColors[currentQuestionIndex % questionColors.Length];
                var optionColor = optionColors[currentQuestionIndex % optionColors.Length];

                // Add the question in bold and colored
                QuizChat.Inlines.Add(new Run($"\nQuestion {currentQuestionIndex + 1}: ")
                {
                    FontWeight = FontWeights.Bold,
                    Foreground = questionColor
                });

                QuizChat.Inlines.Add(new Run(q.Question + "\n")
                {
                    Foreground = questionColor
                });

                if (q.Options != null)
                {
                    foreach (var opt in q.Options)
                    {
                        QuizChat.Inlines.Add(new Run(opt + "\n")
                        {
                            Foreground = optionColor
                        });
                    }
                    QuizChat.Inlines.Add(new Run("(Enter the letter of your answer)\n") { FontStyle = FontStyles.Italic });
                }
                else
                {
                    QuizChat.Inlines.Add(new Run("(Enter True or False)\n") { FontStyle = FontStyles.Italic });
                }
            }
            else
            {
                QuizChat.Inlines.Add(new Run($"\nQuiz complete! Your score: {score}/{questions.Count}\n")
                {
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.DarkSlateGray
                });

                string endMessage = score == questions.Count
                    ? "Excellent! You're a cybersecurity pro!"
                    : score >= 7
                        ? "Great job! You have a solid understanding."
                        : "Keep learning! Cybersecurity is essential.";

                QuizChat.Inlines.Add(new Run(endMessage + "\n")
                {
                    Foreground = Brushes.DarkMagenta,
                    FontWeight = FontWeights.SemiBold
                });

                // Prompt for restart
                QuizChat.Inlines.Add(new Run("\nEnter 1 to try another quiz, or anything else to close.\n")
                {
                    Foreground = Brushes.Gray,
                    FontStyle = FontStyles.Italic
                });

                // Re-enable input for user decision
                AnswerInput.IsEnabled = true;
            }
        }

        // Handle the Submit button click
        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            string answer = AnswerInput.Text.Trim();
            AnswerInput.Text = "";

            // If no answer is provided, prompt the user
            if (currentQuestionIndex >= questions.Count)
            {
                if (answer == "1")
                {
                    // Show improvement message before restarting
                    if (previousScore != -1)
                    {
                        if (score > previousScore)
                        {
                            QuizChat.Inlines.Add(new Run("🎉 Nice improvement from your last attempt!\n")
                            {
                                Foreground = Brushes.Green,
                                FontWeight = FontWeights.Bold
                            });
                        }
                        else if (score == previousScore)
                        {
                            QuizChat.Inlines.Add(new Run("📘 You're consistent — keep sharpening your skills!\n")
                            {
                                Foreground = Brushes.SteelBlue,
                                FontWeight = FontWeights.Bold
                            });
                        }
                        else
                        {
                            QuizChat.Inlines.Add(new Run("💡 Don't worry — you'll improve with more practice!\n")
                            {
                                Foreground = Brushes.DarkOrange,
                                FontWeight = FontWeights.Bold
                            });
                        }
                    }

                    // Save current score and restart fresh
                    previousScore = score;
                    QuizChat.Inlines.Add(new Run("\nStarting a new quiz...\n")
                    {
                        Foreground = Brushes.Gray,
                        FontStyle = FontStyles.Italic
                    });

                    score = 0;
                    currentQuestionIndex = 0;
                    QuizChat.Inlines.Add(new Run("\n----------------------------------------\n"));
                    LoadQuestions();
                    DisplayQuestion();
                }
                else
                {
                    taskAssistant?.LogQuizCompleted(); // ✅ log completion
                    this.Close(); // Exit quiz
                }
                return;
            }

            var q = questions[currentQuestionIndex];

            // Boolean to check if the answer is correct
            bool correct = q.Options != null
                ? string.Equals(answer, q.CorrectAnswer, StringComparison.OrdinalIgnoreCase)
                : string.Equals(answer, q.CorrectAnswer, StringComparison.OrdinalIgnoreCase);

            if (correct)
            {
                QuizChat.Inlines.Add(new Run("✅ Correct! ")
                {
                    Foreground = Brushes.Green,
                    FontWeight = FontWeights.Bold
                });
                score++;
            }
            else
            {
                QuizChat.Inlines.Add(new Run("❌ Incorrect. ")
                {
                    Foreground = Brushes.Red,
                    FontWeight = FontWeights.Bold
                });
            }

            QuizChat.Inlines.Add(new Run(q.Feedback + "\n")
            {
                Foreground = Brushes.Gray
            });

            currentQuestionIndex++;
            DisplayQuestion();
        }
    }
}
