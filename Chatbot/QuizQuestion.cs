using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chatbot
{
    public class QuizQuestion
    {
        // Properties for a quiz question
        public string Question { get; set; }
        public string[] Options { get; set; } // Null for True/False
        public string CorrectAnswer { get; set; }
        public string Feedback { get; set; }
    }
}
