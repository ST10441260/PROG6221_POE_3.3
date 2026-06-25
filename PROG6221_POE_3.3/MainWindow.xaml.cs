using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace PROG6221_POE_3._3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string userName = "Tumiso";

        Random random = new Random();

        List<string> activityLog = new List<string>();

        string lastTopic = "";

        int currentQuestion = 0;

        int score = 0;

        List<QuizQuestion> questions =
            new List<QuizQuestion>();

        string connectionString =
        "server=localhost;database=cybersecurity_db;uid=root;pwd=Orefile@02;";
        public MainWindow()
        {
            InitializeComponent();
            PlayGreeting();

            LoadQuizQuestions();

            ChatBox.AppendText(
            "Bot: Welcome to Cybersecurity Awareness Assistant\n\n");
        }
        private void PlayGreeting()
        {
            try
            {
                string file =
                System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "greeting.wav");

                SoundPlayer player =
                new SoundPlayer(file);

                player.Play();
            }
            catch
            {
            }
        }
        private void AddLog(string action)
        {
            string entry =
            $"{DateTime.Now:G} - {action}";

            activityLog.Add(entry);

            LogListBox.Items.Add(entry);

            if (activityLog.Count > 10)
            {
                LogListBox.Items.RemoveAt(0);
            }
        }
        private void Send_Click(object sender, RoutedEventArgs e)
        {
            string message =
            UserInputBox.Text.ToLower();

            ChatBox.AppendText(
            $"You: {message}\n");

            string response = "";

            if (message.Contains("worried"))
            {
                response =
                "It is understandable to feel worried. Cyber threats affect many people.";
            }

            else if (message.Contains("frustrated"))
            {
                response =
                "Cybersecurity can feel overwhelming. Keep learning step by step.";
            }

            else if (message.Contains("curious"))
            {
                response =
                "Curiosity is great in cybersecurity.";
            }

            else if (message.Contains("password"))
            {
                lastTopic = "password";

                string[] tips =
                {
            "Use unique passwords.",
            "Use symbols and numbers.",
            "Enable MFA."
        };

                response =
                tips[random.Next(tips.Length)];
            }

            else if (message.Contains("phishing"))
            {
                lastTopic = "phishing";

                string[] tips =
                {
            "Never click suspicious links.",
            "Check sender email.",
            "Report phishing emails."
        };

                response =
                tips[random.Next(tips.Length)];
            }

            else if (message.Contains("privacy"))
            {
                lastTopic = "privacy";

                response =
                "Review your privacy settings regularly.";
            }

            else if (message.Contains("tell me more"))
            {
                response =
                $"More information about {lastTopic}: Stay vigilant and keep software updated.";
            }

            else if (message.Contains("activity log"))
            {
                response =
                "See Activity Log tab.";
            }

            else
            {
                response =
                "I didn't quite understand that. Could you rephrase?";
            }

            ChatBox.AppendText(
            $"Bot: {response}\n\n");

            AddLog(
            $"Chatbot Interaction: {message}");

            UserInputBox.Clear();
        }
        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            using (MySqlConnection con =
                  new MySqlConnection(connectionString))
            {
                con.Open();

                string sql =
                @"INSERT INTO Tasks
          (Title,Description,ReminderDate)
          VALUES
          (@t,@d,@r)";

                MySqlCommand cmd =
                new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue(
                "@t", TaskTitleBox.Text);

                cmd.Parameters.AddWithValue(
                "@d", TaskDescriptionBox.Text);

                cmd.Parameters.AddWithValue(
                "@r", ReminderPicker.SelectedDate);

                cmd.ExecuteNonQuery();
            }

            AddLog(
            $"Task Added: {TaskTitleBox.Text}");

            MessageBox.Show("Task Added");
        }
        private void LoadTasks_Click(object sender, RoutedEventArgs e)
        {
            TaskListBox.Items.Clear();

            using (MySqlConnection con =
                  new MySqlConnection(connectionString))
            {
                con.Open();

                string sql =
                "SELECT * FROM Tasks";

                MySqlCommand cmd =
                new MySqlCommand(sql, con);

                MySqlDataReader reader =
                cmd.ExecuteReader();

                while (reader.Read())
                {
                    TaskListBox.Items.Add(
                    $"{reader["TaskID"]} | " +
                    $"{reader["Title"]} | " +
                    $"{reader["Description"]}");
                }
            }

            AddLog("Viewed Tasks");
        }
        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (TaskListBox.SelectedItem == null)
                return;

            string selected =
            TaskListBox.SelectedItem.ToString();

            int id =
            Convert.ToInt32(
            selected.Split('|')[0]);

            using (MySqlConnection con =
                  new MySqlConnection(connectionString))
            {
                con.Open();

                string sql =
                "DELETE FROM Tasks WHERE TaskID=@id";

                MySqlCommand cmd =
                new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue(
                "@id", id);

                cmd.ExecuteNonQuery();
            }

            LoadTasks_Click(null, null);

            AddLog($"Deleted Task {id}");
        }
        public class QuizQuestion
        {
            public string Question { get; set; }

            public string[] Options { get; set; }

            public int CorrectAnswer { get; set; }
        }
        private void LoadQuizQuestions()
        {
            questions.Add(
            new QuizQuestion
            {
                Question =
                "What is phishing?",

                Options =
                new[]
                {
            "Virus",
            "Scam Email",
            "Firewall",
            "Password"
                },

                CorrectAnswer = 1
            });

            questions.Add(
            new QuizQuestion
            {
                Question =
                "Should passwords be shared?",

                Options =
                new[]
                {
            "Yes",
            "No",
            "Sometimes",
            "Maybe"
                },

                CorrectAnswer = 1
            });

            // ADD 8 MORE QUESTIONS
        }
        private void StartQuiz_Click(object sender,
                             RoutedEventArgs e)
        {
            currentQuestion = 0;
            score = 0;

            DisplayQuestion();

            AddLog("Quiz Started");
        }
        private void DisplayQuestion()
        {
            QuizQuestion q =
            questions[currentQuestion];

            QuestionText.Text =
            q.Question;

            OptionA.Content =
            q.Options[0];

            OptionB.Content =
            q.Options[1];

            OptionC.Content =
            q.Options[2];

            OptionD.Content =
            q.Options[3];
        }
        private void Option_Click(object sender,
                          RoutedEventArgs e)
        {
            Button btn =
            (Button)sender;

            QuizQuestion q =
            questions[currentQuestion];

            int selected =
            Array.IndexOf(
            q.Options,
            btn.Content.ToString());

            if (selected ==
               q.CorrectAnswer)
            {
                score++;

                MessageBox.Show(
                "Correct!");
            }
            else
            {
                MessageBox.Show(
                "Incorrect!");
            }

            currentQuestion++;

            if (currentQuestion >=
               questions.Count)
            {
                ScoreText.Text =
                $"Final Score: {score}/{questions.Count}";

                AddLog(
                $"Quiz Completed Score {score}");

                return;
            }

            DisplayQuestion();
        }
    }
}