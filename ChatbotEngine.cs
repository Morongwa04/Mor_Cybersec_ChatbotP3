using System;
using System.Collections.Generic;

namespace Mor_Cybersec_ChatbotP3
{
    public class ChatbotEngine
    {
        private Dictionary<string[], string> _responses = new Dictionary<string[], string>
        {
            { new[]{"password","passwords"}, "🔐 Use a strong password with 12+ characters combining letters, numbers, and symbols. Never reuse passwords across sites. Consider a password manager!" },
            { new[]{"phishing","phish"}, "🎣 Phishing is when attackers trick you into revealing personal info via fake emails or websites. Always verify the sender's email address before clicking links." },
            { new[]{"2fa","two factor","two-factor","authentication"}, "🛡️ Two-Factor Authentication (2FA) adds an extra layer of security. Even if someone steals your password, they can't log in without the second factor." },
            { new[]{"malware","virus","trojan"}, "🦠 Malware is malicious software designed to harm your device. Keep your antivirus updated and never download files from untrusted sources." },
            { new[]{"vpn"}, "🌐 A VPN (Virtual Private Network) encrypts your internet traffic, protecting your data especially on public Wi-Fi networks." },
            { new[]{"ransomware"}, "💰 Ransomware encrypts your files and demands payment. Back up your data regularly and never open suspicious email attachments." },
            { new[]{"firewall"}, "🧱 A firewall monitors network traffic and blocks unauthorised access. Always keep your firewall enabled." },
            { new[]{"scam","fraud"}, "⚠️ Scams often create urgency. If something feels too good to be true, it probably is. Never send money to strangers online." },
            { new[]{"privacy","private"}, "👁️ Protect your privacy by reviewing app permissions, using private browsing, and being careful what you share on social media." },
            { new[]{"wifi","public wifi"}, "📡 Avoid using public Wi-Fi for sensitive activities. Use a VPN if you must connect to a public network." },
            { new[]{"task","reminder","add task"}, "📋 Use the Tasks button above to add and manage your cybersecurity tasks with reminders!" },
            { new[]{"quiz","game","test"}, "🎮 Click the Quiz button above to test your cybersecurity knowledge!" },
            { new[]{"log","activity","history"}, "📜 Click the Activity Log button above to see a summary of your session!" },
            { new[]{"hello","hi","hey",}, "👋 Hello! How can I help you stay safe online today?" },
            { new[]{"help"}, "💡 You can ask me about: Passwords, Phishing, 2FA, Malware, VPN, Ransomware, Firewall, Scams, or Privacy." },
            { new[]{"bye","goodbye","exit"}, "👋 Stay safe online! Goodbye!" }
        };

        public string GetResponse(string input, string userName)
        {
            string lower = input.ToLower();

            foreach (var pair in _responses)
            {
                foreach (string keyword in pair.Key)
                {
                    if (lower.Contains(keyword))
                    {
                        ActivityLog.Add($"Keyword detected: '{keyword}' — response given.");
                        return pair.Value;
                    }
                }
            }

            ActivityLog.Add($"Unrecognised input from {userName}: '{input}'");
            return $"🤔 I didn't quite understand that, {userName}. Try asking about passwords, phishing, 2FA, malware, VPN, or ransomware!";
        }
    }
}