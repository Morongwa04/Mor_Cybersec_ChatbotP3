using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Media;

namespace Mor_Cybersec_ChatbotP3
{
    public partial class MainWindow : Window
    {
        private ChatbotEngine _engine = new ChatbotEngine();
        private string _userName = "";
        private bool _nameAsked = false;

        public MainWindow()
        {
            InitializeComponent();
            AddBotMessage("Welcome to Mor CyberSec Chatbot P3!\n\nI am here to help you stay safe online.\n\nWhat is your name?");
            _nameAsked = true;

            try
            {
                SoundPlayer player = new SoundPlayer(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Mor_record.wav"));
                player.Play();
            }
            catch { }
        }

        private void BtnSend_Click(object sender, RoutedEventArgs e) => ProcessInput();
        private void TxtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) ProcessInput();
        }

        private void ProcessInput()
        {
            string input = TxtInput.Text.Trim();
            if (string.IsNullOrEmpty(input)) return;

            AddUserMessage(input);
            TxtInput.Clear();

            if (_nameAsked && string.IsNullOrEmpty(_userName))
            {
                _userName = input;
                _nameAsked = false;
                ActivityLog.Add($"User identified as: {_userName}");
                AddBotMessage($"Nice to meet you, {_userName}! 👋\n\nYou can ask me about:\n• Passwords, Phishing, Scams\n• Privacy, VPNs, Malware\n• Firewalls, 2FA, Ransomware\n\nOr use the buttons above to access Tasks, Quiz, and Activity Log.");
                return;
            }

            string response = _engine.GetResponse(input, _userName);
            AddBotMessage(response);
        }

        private void AddBotMessage(string text)
        {
            var border = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(61, 0, 112)),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(12),
                Margin = new Thickness(0, 6, 60, 6),
                HorizontalAlignment = HorizontalAlignment.Left
            };
            var tb = new TextBlock
            {
                Text = "🤖 " + text,
                Foreground = Brushes.White,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 13,
                TextWrapping = TextWrapping.Wrap
            };
            border.Child = tb;
            ChatPanel.Children.Add(border);
            ChatScroll.ScrollToEnd();
        }

        private void AddUserMessage(string text)
        {
            var border = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(100, 0, 60)),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(12),
                Margin = new Thickness(60, 6, 0, 6),
                HorizontalAlignment = HorizontalAlignment.Right
            };
            var tb = new TextBlock
            {
                Text = "👤 " + text,
                Foreground = Brushes.White,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 13,
                TextWrapping = TextWrapping.Wrap
            };
            border.Child = tb;
            ChatPanel.Children.Add(border);
            ChatScroll.ScrollToEnd();
        }

        private void BtnChat_Click(object sender, RoutedEventArgs e)
        {
            AddBotMessage("You're already in the chat! Type your cybersecurity question below. 🔒");
        }

        private void BtnTasks_Click(object sender, RoutedEventArgs e)
        {
            ActivityLog.Add("User opened Task Assistant window.");
            var taskWindow = new TaskWindow();
            taskWindow.ShowDialog();
        }

        private void BtnQuiz_Click(object sender, RoutedEventArgs e)
        {
            ActivityLog.Add("User started the Cybersecurity Quiz.");
            var quizWindow = new QuizWindow();
            quizWindow.ShowDialog();
        }

        private void BtnLog_Click(object sender, RoutedEventArgs e)
        {
            string log = ActivityLog.GetLog();
            AddBotMessage("📜 Activity Log:\n\n" + log);
        }
    }
}