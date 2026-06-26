using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Mor_Cybersec_ChatbotP3
{
    public partial class QuizWindow : Window
    {
        private int _currentIndex = 0;
        private int _score = 0;
        private List<QuizQuestion> _questions;

        public QuizWindow()
        {
            InitializeComponent();
            LoadQuestions();
            ShowQuestion();
        }

        private void LoadQuestions()
        {
            _questions = new List<QuizQuestion>
            {
                new QuizQuestion("What should you do if you receive an email asking for your password?",
                    new[]{"Reply with your password","Delete the email","Report it as phishing","Ignore it"}, 2,
                    "✅ Correct! Reporting phishing emails helps protect others from scams."),

                new QuizQuestion("What does 2FA stand for?",
                    new[]{"Two Factor Authentication","Two File Access","Twice Failed Attempt","Two Firewall Access"}, 0,
                    "✅ Two-Factor Authentication adds an extra layer of security beyond just a password."),

                new QuizQuestion("True or False: Using the same password for multiple accounts is safe.",
                    new[]{"True","False"}, 1,
                    "✅ False! If one account is hacked, all accounts with the same password are at risk."),

                new QuizQuestion("What is malware?",
                    new[]{"A type of hardware","Malicious software designed to harm devices","A security tool","A type of firewall"}, 1,
                    "✅ Malware is malicious software including viruses, trojans, and ransomware."),

                new QuizQuestion("What does a VPN do?",
                    new[]{"Speeds up your internet","Blocks all ads","Encrypts your internet traffic","Removes viruses"}, 2,
                    "✅ A VPN encrypts your traffic, keeping your data private especially on public Wi-Fi."),

                new QuizQuestion("What is ransomware?",
                    new[]{"Software that speeds up your PC","Malware that encrypts files and demands payment","A type of antivirus","A browser extension"}, 1,
                    "✅ Ransomware locks your files and demands payment — always back up your data!"),

                new QuizQuestion("True or False: Public Wi-Fi is always safe to use for banking.",
                    new[]{"True","False"}, 1,
                    "✅ False! Public Wi-Fi is vulnerable to attacks. Use a VPN or mobile data for banking."),

                new QuizQuestion("What is phishing?",
                    new[]{"A type of fishing sport","Tricking users into revealing personal info via fake messages","A network security tool","A password manager"}, 1,
                    "✅ Phishing uses fake emails or websites to steal your personal information."),

                new QuizQuestion("A strong password should be:",
                    new[]{"Your name and birthdate","At least 12 characters with letters, numbers and symbols","Just numbers","The word 'password'"}, 1,
                    "✅ Strong passwords are long and complex. Use a password manager to remember them!"),

                new QuizQuestion("What is a firewall?",
                    new[]{"A physical wall that protects servers","Software or hardware that monitors and controls network traffic","A type of malware","An encryption tool"}, 1,
                    "✅ A firewall acts as a barrier between your device and unauthorised network access."),

                new QuizQuestion("True or False: You should click links in emails from unknown senders.",
                    new[]{"True","False"}, 1,
                    "✅ False! Links in unknown emails could lead to phishing sites or malware downloads."),

                new QuizQuestion("What is social engineering in cybersecurity?",
                    new[]{"Building social media apps","Manipulating people into revealing confidential info","Engineering social networks","Creating user profiles"}, 1,
                    "✅ Social engineering exploits human psychology rather than technical vulnerabilities.")
            };
        }

        private void ShowQuestion()
        {
            if (_currentIndex >= _questions.Count)
            {
                ShowFinalScore();
                return;
            }

            var q = _questions[_currentIndex];
            TxtProgress.Text = $"Question {_currentIndex + 1} of {_questions.Count}";
            TxtScore.Text = $"Score: {_score}";
            TxtQuestion.Text = q.Question;

            var answerButtons = new[] { BtnA, BtnB, BtnC, BtnD };

            for (int i = 0; i < answerButtons.Length; i++)
            {
                if (i < q.Options.Length)
                {
                    answerButtons[i].Content = $"{(char)('A' + i)}) {q.Options[i]}";
                    answerButtons[i].Visibility = Visibility.Visible;
                    answerButtons[i].Background = new SolidColorBrush(Color.FromRgb(42, 0, 80));
                    answerButtons[i].IsEnabled = true;
                }
                else
                {
                    answerButtons[i].Visibility = Visibility.Collapsed;
                }
            }

            FeedbackBorder.Visibility = Visibility.Collapsed;
            BtnNext.Visibility = Visibility.Collapsed;
        }

        private void BtnAnswer_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            int selected = int.Parse(btn.Tag.ToString());
            var q = _questions[_currentIndex];

            var answerButtons = new[] { BtnA, BtnB, BtnC, BtnD };
            foreach (var b in answerButtons) b.IsEnabled = false;

            if (selected == q.CorrectIndex)
            {
                _score++;
                btn.Background = new SolidColorBrush(Color.FromRgb(0, 100, 0));
                TxtFeedback.Text = q.Explanation;
                TxtFeedback.Foreground = new SolidColorBrush(Colors.LightGreen);
            }
            else
            {
                btn.Background = new SolidColorBrush(Color.FromRgb(139, 0, 0));
                answerButtons[q.CorrectIndex].Background = new SolidColorBrush(Color.FromRgb(0, 100, 0));
                TxtFeedback.Text = "❌ Incorrect. " + q.Explanation.Replace("✅ Correct! ", "").Replace("✅ ", "");
                TxtFeedback.Foreground = new SolidColorBrush(Colors.OrangeRed);
            }

            TxtScore.Text = $"Score: {_score}";
            FeedbackBorder.Visibility = Visibility.Visible;
            BtnNext.Visibility = Visibility.Visible;
            ActivityLog.Add($"Quiz question {_currentIndex + 1} answered. Score: {_score}");
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            _currentIndex++;
            ShowQuestion();
        }

        private void ShowFinalScore()
        {
            TxtQuestion.Text = "🎉 Quiz Complete!";
            BtnA.Visibility = BtnB.Visibility = BtnC.Visibility = BtnD.Visibility = Visibility.Collapsed;
            BtnNext.Visibility = Visibility.Collapsed;

            string feedback;
            if (_score >= 10) feedback = "🏆 Outstanding! You're a cybersecurity pro!";
            else if (_score >= 7) feedback = "👍 Great job! Keep learning to stay safe online!";
            else if (_score >= 5) feedback = "📚 Not bad! Review the topics you missed.";
            else feedback = "💡 Keep learning! Cybersecurity is important for everyone.";

            TxtFeedback.Text = $"Your final score: {_score} out of {_questions.Count}\n\n{feedback}";
            TxtFeedback.Foreground = new SolidColorBrush(Colors.White);
            FeedbackBorder.Visibility = Visibility.Visible;
            ActivityLog.Add($"Quiz completed. Final score: {_score}/{_questions.Count}");
        }
    }

    public class QuizQuestion
    {
        public string Question { get; set; }
        public string[] Options { get; set; }
        public int CorrectIndex { get; set; }
        public string Explanation { get; set; }

        public QuizQuestion(string question, string[] options, int correctIndex, string explanation)
        {
            Question = question;
            Options = options;
            CorrectIndex = correctIndex;
            Explanation = explanation;
        }
    }
}