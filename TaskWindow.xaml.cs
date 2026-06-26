using System;
using System.Collections.Generic;
using System.Windows;
using MySql.Data.MySqlClient;

namespace Mor_Cybersec_ChatbotP3
{
    public partial class TaskWindow : Window
    {
        private string connStr = "server=127.0.0.1;port=3306;database=cybersec_chatbot;uid=root;password=;Morongwaa5#";

        public TaskWindow()
        {
            InitializeComponent();
            LoadTasks();
        }

        private MySqlConnection GetConnection()
        {
            return new MySqlConnection(connStr);
        }

        private void LoadTasks()
        {
            var tasks = new List<CyberTask>();
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT id, title, description, reminder_date, is_completed FROM tasks";
                    using (var cmd = new MySqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tasks.Add(new CyberTask
                            {
                                Id = reader.GetInt32(0),
                                Title = reader.GetString(1),
                                Description = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                ReminderDate = reader.IsDBNull(3) ? "None" : reader.GetDateTime(3).ToString("yyyy-MM-dd"),
                                IsCompleted = reader.GetInt32(4) == 1 ? "Yes" : "No"
                            });
                        }
                    }
                }
                TaskListView.ItemsSource = tasks;
                TxtStatus.Text = $"✅ {tasks.Count} task(s) loaded.";
            }
            catch (Exception ex)
            {
                TxtStatus.Text = "❌ Error loading tasks: " + ex.Message;
            }
        }

        private void BtnAddTask_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTitle.Text))
            {
                TxtStatus.Text = "⚠️ Please enter a task title.";
                return;
            }

            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO tasks (title, description, reminder_date) VALUES (@title, @desc, @date)";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@title", TxtTitle.Text);
                        cmd.Parameters.AddWithValue("@desc", TxtDescription.Text);
                        cmd.Parameters.AddWithValue("@date", DpReminder.SelectedDate.HasValue
                            ? (object)DpReminder.SelectedDate.Value : DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }

                ActivityLog.Add($"Task added: '{TxtTitle.Text}'");
                TxtStatus.Text = $"✅ Task '{TxtTitle.Text}' added successfully!";
                TxtTitle.Clear();
                TxtDescription.Clear();
                DpReminder.SelectedDate = null;
                LoadTasks();
            }
            catch (Exception ex)
            {
                TxtStatus.Text = "❌ Error adding task: " + ex.Message;
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (TaskListView.SelectedItem is CyberTask selected)
            {
                try
                {
                    using (var conn = GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM tasks WHERE id = @id";
                        using (var cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selected.Id);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    ActivityLog.Add($"Task deleted: '{selected.Title}'");
                    TxtStatus.Text = $"🗑️ Task '{selected.Title}' deleted.";
                    LoadTasks();
                }
                catch (Exception ex)
                {
                    TxtStatus.Text = "❌ Error deleting task: " + ex.Message;
                }
            }
            else
            {
                TxtStatus.Text = "⚠️ Please select a task to delete.";
            }
        }

        private void BtnComplete_Click(object sender, RoutedEventArgs e)
        {
            if (TaskListView.SelectedItem is CyberTask selected)
            {
                try
                {
                    using (var conn = GetConnection())
                    {
                        conn.Open();
                        string query = "UPDATE tasks SET is_completed = 1 WHERE id = @id";
                        using (var cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selected.Id);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    ActivityLog.Add($"Task marked complete: '{selected.Title}'");
                    TxtStatus.Text = $"✅ Task '{selected.Title}' marked as completed!";
                    LoadTasks();
                }
                catch (Exception ex)
                {
                    TxtStatus.Text = "❌ Error updating task: " + ex.Message;
                }
            }
            else
            {
                TxtStatus.Text = "⚠️ Please select a task to mark complete.";
            }
        }
    }

    public class CyberTask
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ReminderDate { get; set; }
        public string IsCompleted { get; set; }
    }
}