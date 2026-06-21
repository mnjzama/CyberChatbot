# 🛡️ Cybersecurity Chatbot (WPF Application)

Welcome to the **Cybersecurity Awareness Chatbot** — a WPF-based interactive assistant built in C# to help users learn key cybersecurity practices through natural conversation. This intelligent chatbot simulates engaging interaction using keyword recognition, sentiment analysis, task reminders, and a quiz module.

---

## 📌 Features

* 🖼️ **ASCII Art Intro** with color-coded chatbot welcome message
* 🧠 **User Memory** – remembers your name & favorite cybersecurity topic
* 💬 **Keyword Recognition** for greetings, questions, and topic triggers
* 🎭 **Sentiment Detection** adjusts tone based on user emotion
* ✅ **Robust Input Validation** for short, empty, or unclear input
* 🧠 **Dynamic Advice** based on remembered favorite topics
* 📋 **Task Assistant** – create, list, and manage reminders
* 🧪 **Quiz Game** on cybersecurity awareness with feedback
* 🎨 **Styled Output** using `TextBlock.Inlines` for color and emphasis
* 📖 **Typing Simulation** for more natural chatbot response feel

---

## 🚀 Getting Started

### 🧰 Prerequisites

* Visual Studio 2022 or newer (Community Edition works)
* .NET 6 SDK or later
* Windows OS (for WAV playback support)

---

### 🛠️ Setup Instructions

1. **Clone the Repository:**

```bash
git clone [https://github.com/VCWVL/prog6221-poe-ST10450036.git](https://github.com/mnjzama/CyberChatbot.git)
```

2. **Open the Project in Visual Studio:**

* Launch Visual Studio
* Go to `File > Open > Project/Solution`
* Open the `.sln` file from the cloned directory

3. **Configure Audio File:**

* Ensure `greeting.wav` is placed inside a folder named `audio` in the project root
* Right-click the file in Solution Explorer → Properties → Set **Copy to Output Directory** to **Copy always**

4. **Build the Project:**

* Press `Ctrl + Shift + B`

5. **Run the Application:**

* Press `Ctrl + F5` or choose `Start Without Debugging`

---

## 💡 How It Works

### Application Flow

1. **Voice Greeting + ASCII Art** welcome screen
2. User enters **name** and **favorite topic**
3. Main chat loop starts, where the user can:

   * Greet the chatbot (“hi”, “how are you?”)
   * Ask about cybersecurity topics (“tell me about passwords”)
   * Launch the quiz with “quiz” or “test me”
   * Open the task assistant with “remind me” or “add a task”
4. Chatbot adjusts tone based on emotional sentiment
5. Chatbot remembers favorite topic and can recall it on request
6. Handles invalid or empty input gracefully

---

## 🧱 Project Structure

### 📂 Classes

| Class                                           | Description                                                      |
| ----------------------------------------------- | ---------------------------------------------------------------- |
| `VoiceGreeting.cs`                              | Plays greeting audio using `System.Media.SoundPlayer`            |
| `AsciiDisplay.cs`                               | Displays ASCII art and divider graphics                          |
| `UserInteraction.cs`                            | Manages user input for name, topic, and validation               |
| `InputValidation.cs`                            | Handles empty, short, and ambiguous inputs                       |
| `ResponseSystem.cs`                             | Core logic: keyword matching, response generation, memory & tone |
| `SentimentDetection.cs`                         | Detects emotion from phrases like “I’m worried” or “I’m happy”   |
| `MemoryManager.cs`                              | Stores and retrieves username and favorite topic                 |
| `Task.cs`, `TaskManager.cs`, `TaskAssistant.cs` | Define and manage reminders and chatbot task assistant mode      |
| `QuizQuestion.cs`                               | Stores question text, options, answers, and feedback             |
| `ActivityLog.cs`                                | (Optional) Logs user messages or task history                    |

### 🪟 Windows

| Window            | Role                                                           |
| ----------------- | -------------------------------------------------------------- |
| `MainWindow.xaml` | Main chat interface (chatbox, response area, user input)       |
| `QuizWindow.xaml` | Popup for multiple-choice cybersecurity quiz                   |
| `TaskWindow.xaml` | Assistant interface to add, view, and clear user-defined tasks |

---

# 🎥 Demonstration Videos

## Part 1
- Video Demonstration: [https://youtu.be/MiDZB6ZcMaw](https://youtu.be/MiDZB6ZcMaw)

## Part 2
- Video Demonstration: [https://youtu.be/2vYEh0IAYwE](https://youtu.be/2vYEh0IAYwE)

## Final Demonstration
- Video Demonstration: [https://youtu.be/G8KdgL9lZRA](https://youtu.be/G8KdgL9lZRA)

---

## 🧠 Lessons Learned

* Designing scalable, event-driven chatbot logic in a WPF environment
* Improving chatbot UX with dynamic styling, sentiment, and typing effects
* Separating concerns via modular class design
* Enhancing interactivity with memory and response personalization
* Transitioning from console-based to GUI applications

---

## 🙋‍♂️ Author

Name: **Mandlenkosi Njabulo Zama**

---
