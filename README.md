# Mor_Cybersec_ChatbotP3
# Mor CyberSec Chatbot P3 🔐

A Cybersecurity Awareness Chatbot built with C# WPF for the Programming 2A Module (Part 3 POE).

---

## 📋 Description

Mor CyberSec Chatbot P3 is a GUI-based cybersecurity awareness application that helps users stay safe online. It features a task assistant, cybersecurity quiz, NLP keyword detection, and an activity log.

---

## ✨ Features

### 🔒 Cybersecurity Chat
- Ask the chatbot about cybersecurity topics
- Topics include: Passwords, Phishing, 2FA, Malware, VPNs, Ransomware, Firewalls, and Scams
- NLP keyword detection recognises different ways users phrase questions

### 📋 Task Assistant
- Add cybersecurity-related tasks with a title, description and reminder date
- View all tasks in a list
- Mark tasks as completed or delete them
- All tasks are stored in a MySQL database

### 🎮 Cybersecurity Quiz
- 12 questions covering cybersecurity topics
- Multiple choice and true/false question formats
- Immediate feedback after each answer
- Final score with personalised feedback message

### 📜 Activity Log
- Records all chatbot actions with timestamps
- Tracks keywords detected, tasks added, and quiz attempts
- Viewable at any time during the session

---

## 🛠️ Technologies Used

- C# WPF (.NET Framework)
- XAML
- MySQL Database
- MySql.Data NuGet Package
- Visual Studio 2022

---

## ⚙ How to Run

1. Clone this repository
2. Open `Mor_Cybersec_ChatbotP3.sln` in Visual Studio
3. Install MySQL and create the database:
```sql
CREATE DATABASE cybersec_chatbot;
USE cybersec_chatbot;
CREATE TABLE tasks (
    id INT AUTO_INCREMENT PRIMARY KEY,
    title VARCHAR(255) NOT NULL,
    description TEXT,
    reminder_date DATE,
    is_completed TINYINT(1) DEFAULT 0,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
