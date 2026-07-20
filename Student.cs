using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QUIZ_MANAGMENT_SYSTEM
{
    public partial class Student : Form
    {
        string UserName;

        public Student(string username)
        {
            InitializeComponent();

            UserName = username;

            WelcomeLabel.Text = "Welcome, " + username + "!";

            LoadQuizzes();
            LoadResults();
        }

        private void Student_Load(object sender, EventArgs e)
        {

        }

        // ============================
        // LOAD QUIZZES FROM FILES
        // ============================
        private void LoadQuizzes()
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("Quiz ID");
                dt.Columns.Add("Quiz Title");
                dt.Columns.Add("Subject");

                string basePath = Path.Combine(
                    Application.StartupPath,
                    "Users",
                    "Teacher"
                );

                if (!Directory.Exists(basePath))
                {
                    dataGridView2.DataSource = dt;
                    return;
                }

                foreach (string teacherFolder in Directory.GetDirectories(basePath))
                {
                    string teacherName = Path.GetFileName(teacherFolder);

                    foreach (string subjectFolder in Directory.GetDirectories(teacherFolder))
                    {
                        string subject = Path.GetFileName(subjectFolder);

                        foreach (string quizFile in Directory.GetFiles(subjectFolder, "Quiz*.txt"))
                        {
                            string fileName = Path.GetFileNameWithoutExtension(quizFile);
                            string quizNo = fileName.Replace("Quiz", "");

                            string[] lines = File.ReadAllLines(quizFile);

                            if (lines.Length == 0)
                                continue;

                            // OPTIONAL: owner check (kept for safety)
                            string owner = lines[0];

                            dt.Rows.Add(
                                quizNo,
                                teacherName,
                                subject
                            );
                        }
                    }
                }

                dataGridView2.DataSource = dt;

                dataGridView2.ReadOnly = true;
                dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView2.MultiSelect = false;
                dataGridView2.AllowUserToAddRows = false;
                dataGridView2.AllowUserToDeleteRows = false;
                dataGridView2.RowHeadersVisible = false;
                dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                foreach (DataGridViewColumn col in dataGridView2.Columns)
                {
                    col.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Quizzes:\n" + ex.Message);
            }
        }

        // ============================
        // LOAD RESULTS (FILE BASED)
        // ============================
        private void LoadResults()
        {
            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("Subject");
                dt.Columns.Add("Quiz No");
                dt.Columns.Add("Score");
                dt.Columns.Add("Total Marks");
                dt.Columns.Add("Percentage");
                dt.Columns.Add("Result");

                string resultPath = Path.Combine(
                    Application.StartupPath,
                    "Users",
                    "Results",
                    UserName
                );

                if (!Directory.Exists(resultPath))
                {
                    dataGridView1.DataSource = dt;
                    return;
                }

                foreach (string file in Directory.GetFiles(resultPath, "*.txt"))
                {
                    string[] lines = File.ReadAllLines(file);

                    if (lines.Length < 5)
                        continue;

                    string subject = lines[0];
                    string quizNo = lines[1];

                    int score = int.Parse(lines[2]);
                    int total = int.Parse(lines[3]);

                    double percentage =
                        (total == 0) ? 0 : (score * 100.0 / total);

                    string result = percentage >= 50 ? "PASS" : "FAIL";

                    dt.Rows.Add(
                        subject,
                        quizNo,
                        score,
                        total,
                        percentage.ToString("0.00"),
                        result
                    );
                }

                dataGridView1.DataSource = dt;

                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.AllowUserToDeleteRows = false;
                dataGridView1.RowHeadersVisible = false;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dataGridView1.CellFormatting += DataGridView1_CellFormatting;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Results:\n" + ex.Message);
            }
        }

        private void DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "Result")
            {
                if (e.Value != null)
                {
                    if (e.Value.ToString() == "PASS")
                    {
                        e.CellStyle.ForeColor = Color.Green;
                        e.CellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                    }
                    else if (e.Value.ToString() == "FAIL")
                    {
                        e.CellStyle.ForeColor = Color.Red;
                        e.CellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                    }
                }
            }
        }

        // ============================
        // LOGOUT
        // ============================

        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (res == DialogResult.Yes)
            {
                WelcomePage welcome = new WelcomePage();
                welcome.Show();
                this.Hide();
            }
        }


        // ============================
        // START QUIZ (FIXED)
        // ============================
        private void SelectQuiz_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Please select a quiz first!");
                return;
            }

            try
            {
                DataGridViewRow row = dataGridView2.CurrentRow;

                int quizNo = Convert.ToInt32(row.Cells["Quiz ID"].Value);

                string subject = row.Cells["Subject"].Value.ToString();

                DialogResult res = MessageBox.Show(
                    "Subject: " + subject +
                    "\nQuiz No: " + quizNo +
                    "\n\nReady to begin?",
                    "Start Quiz",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (res == DialogResult.Yes)
                {
                    QuizAttempt attempt =
                        new QuizAttempt(UserName, subject, quizNo);

                    attempt.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error starting quiz:\n" + ex.Message);
            }
        }

        private void Refresh_Click(object sender, EventArgs e)
        {
            LoadQuizzes();
            LoadResults();
        }
    }
}