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
    /// Interaction logic for TaskWindow.xaml
    /// </summary>
    public partial class TaskWindow : Window
    {
        private TaskAssistant taskAssistant;

        public TaskWindow()
        {
            InitializeComponent();
        }

        public void SetAssistant(TaskAssistant assistant)
        {
            taskAssistant = assistant;

            // Redirect output to the TaskDisplay TextBlock
            taskAssistant.SetOutputCallback(AppendToTaskDisplay);

            // Start the assistant logic
            taskAssistant.Start();

            // Play the Fade-In animation when the window is loaded
            var fadeInAnimation = (Storyboard)FindResource("FadeInAnimation");
            fadeInAnimation.Begin();

            // Start rotating rings animations
            var rotateLeft = (Storyboard)FindResource("RotateForeverLeft");
            rotateLeft.Begin();

            var rotateRight = (Storyboard)FindResource("RotateForeverRight");
            rotateRight.Begin();
        }

        private void OnWindowClose(object sender, RoutedEventArgs e)
        {
            var fadeOutAnimation = (Storyboard)FindResource("FadeOutAnimation");
            fadeOutAnimation.Begin();
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            string input = TaskInput.Text.Trim();
            if (!string.IsNullOrEmpty(input))
            {
                AppendToTaskDisplay($"\nYou: {input}\n");
                taskAssistant.HandleInput(input);
                TaskInput.Clear();
            }
        }

        private void AppendToTaskDisplay(string message)
        {
            TaskDisplay.Text += $"{message}";
        }

        internal void AppendToChat(object message)
        {
            throw new NotImplementedException();
        }
    }
}
