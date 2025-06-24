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

        public QuizWindow()
        {
            InitializeComponent();

            // Play the Fade-In animation for the quiz heading
            var fadeInHeadingAnimation = (Storyboard)FindResource("FadeInHeadingAnimation");
            fadeInHeadingAnimation.Begin();

            // Play the Slide-In animation for the quiz chat area
            var slideInAnimation = (Storyboard)FindResource("SlideInAnimation");
            slideInAnimation.Begin();

            // Play the Fade-In animation for the submit button
            var fadeInButtonAnimation = (Storyboard)FindResource("FadeInButtonAnimation");
            fadeInButtonAnimation.Begin();

            LoadQuestions();
            DisplayQuestion();
        }

        private void LoadQuestions()
        {
            questions = new List<QuizQuestion>
        {
            new QuizQuestion { Question = "What does MFA stand for?", Options = new[] { "A. Multi-Factor Authentication", "B. Manual Firewall Access", "C. Malware Filtering Algorithm" }, CorrectAnswer = "A", Feedback = "MFA adds an extra layer of security." },
            new QuizQuestion { Question = "True or False: A strong password contains symbols, numbers, and both uppercase and lowercase letters.", CorrectAnswer = "True", Feedback = "Correct! Strong passwords are harder to guess." },
            new QuizQuestion { Question = "Which of the following is a form of phishing?", Options = new[] { "A. Sending malware through USB", "B. Fake login emails", "C. Brute force attack" }, CorrectAnswer = "B", Feedback = "Correct! Phishing uses fake emails to steal credentials." },
            new QuizQuestion { Question = "True or False: Public Wi-Fi is always safe if it doesn't ask for a password.", CorrectAnswer = "False", Feedback = "Correct. Public Wi-Fi is risky without encryption." },
            new QuizQuestion { Question = "What does VPN stand for?", Options = new[] { "A. Virtual Private Network", "B. Verified Protection Network", "C. Virus Prevention Node" }, CorrectAnswer = "A", Feedback = "Correct. VPN encrypts your internet traffic." },
            new QuizQuestion { Question = "True or False: Antivirus software can detect all cyber threats.", CorrectAnswer = "False", Feedback = "Correct. No software can detect everything." },
            new QuizQuestion { Question = "Which is a secure way to store passwords?", Options = new[] { "A. In a text file", "B. In a password manager", "C. In your email drafts" }, CorrectAnswer = "B", Feedback = "Password managers encrypt your passwords securely." },
            new QuizQuestion { Question = "True or False: HTTPS websites are more secure than HTTP.", CorrectAnswer = "True", Feedback = "Correct! The 'S' stands for secure." },
            new QuizQuestion { Question = "Which of the following is a sign of a phishing website?", Options = new[] { "A. HTTPS in the address", "B. Misspelled domain name", "C. Professional layout" }, CorrectAnswer = "B", Feedback = "Correct. Phishing sites often imitate real sites with slight typos." },
            new QuizQuestion { Question = "True or False: It's safe to reuse the same password across accounts.", CorrectAnswer = "False", Feedback = "Reusing passwords makes all your accounts vulnerable." }
        };
        }

        private void DisplayQuestion()
        {
            if (currentQuestionIndex < questions.Count)
            {
                var q = questions[currentQuestionIndex];
                QuizChat.Text += $"\nQuestion {currentQuestionIndex + 1}: {q.Question}\n";

                if (q.Options != null)
                {
                    foreach (var opt in q.Options)
                        QuizChat.Text += opt + "\n";
                    QuizChat.Text += "(Enter the letter of your answer)\n";
                }
                else
                {
                    QuizChat.Text += "(Enter True or False)\n";
                }
            }
            else
            {
                QuizChat.Text += $"\nQuiz complete! Your score: {score}/{questions.Count}";

                if (score == questions.Count)
                    QuizChat.Text += "\nExcellent! You're a cybersecurity pro!";
                else if (score >= 7)
                    QuizChat.Text += "\nGreat job! You have a solid understanding.";
                else
                    QuizChat.Text += "\nKeep learning! Cybersecurity is essential.";

                AnswerInput.IsEnabled = false;
            }
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            string answer = AnswerInput.Text.Trim();
            var q = questions[currentQuestionIndex];

            bool correct = false;
            if (q.Options != null)
                correct = string.Equals(answer, q.CorrectAnswer, StringComparison.OrdinalIgnoreCase);
            else
                correct = string.Equals(answer, q.CorrectAnswer, StringComparison.OrdinalIgnoreCase);

            if (correct)
            {
                QuizChat.Text += $"✅ Correct! {q.Feedback}\n";
                score++;
            }
            else
            {
                QuizChat.Text += $"❌ Incorrect. {q.Feedback}\n";
            }

            currentQuestionIndex++;
            AnswerInput.Text = "";
            DisplayQuestion();
        }
    }

}
