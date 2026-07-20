using System;
using System.Windows.Forms;
using System.IO;
namespace QUIZ_MANAGMENT_SYSTEM
{
    public partial class CreateQuiz : Form
    {
        string UserName;
        public CreateQuiz(string username)
        {
            InitializeComponent();
            UserName = username;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void AddquestionExit_Click(object sender, EventArgs e)
        {
            Teacher teacher = new Teacher(UserName);
            teacher.Show();
            this.Hide();
        }

        
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private void Mathrd_CheckedChanged(object sender, EventArgs e)
        {
            if (Mathrd.Checked) { subjecttxt.Text = "Math"; subjecttxt.Enabled = true; }
        }
        private void Sciencerd_CheckedChanged(object sender, EventArgs e)
        {
            if (Sciencerd.Checked) { subjecttxt.Text = "Science"; subjecttxt.Enabled = true; }
        }

        private void Engrd_CheckedChanged(object sender, EventArgs e)
        {
            if (Engrd.Checked) { subjecttxt.Text = "English"; subjecttxt.Enabled = true; }
        }
        private void subjecttxt_TextChanged(object sender, EventArgs e)
        {
            subjecttxt.Enabled = false;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string basePath = Path.Combine(Application.StartupPath, "Users", "Teacher", UserName);

                string subject = subjecttxt.Text.Trim();
                string quizInput = quiznotxt.Text.Trim();

                if (string.IsNullOrEmpty(subject))
                {
                    MessageBox.Show("Please select a subject.");
                    return;
                }

                // Subject folder
                string subjectPath = Path.Combine(basePath, subject);

                if (!Directory.Exists(subjectPath))
                {
                    Directory.CreateDirectory(subjectPath);
                }

                // ===============================
                // 1. DETERMINE QUIZ NUMBER
                // ===============================
                int quizNo = 0;

                if (string.IsNullOrEmpty(quizInput))
                {
                    // Auto create new quiz number
                    var existingQuizzes = Directory.GetFiles(subjectPath, "Quiz*.txt");

                    quizNo = existingQuizzes.Length + 1;
                }
                else
                {
                    if (!int.TryParse(quizInput, out quizNo))
                    {
                        MessageBox.Show("Invalid Quiz Number.");
                        return;
                    }
                }

                string quizFile = Path.Combine(subjectPath, $"Quiz{quizNo}.txt");

                // ===============================
                // 2. CREATE QUIZ FILE IF NOT EXISTS
                // ===============================
                bool isNewQuiz = false;

                if (!File.Exists(quizFile))
                {
                    isNewQuiz = true;

                    // First line = Teacher ID (ownership)
                    File.WriteAllText(quizFile, UserName + Environment.NewLine);
                }

                // ===============================
                // 3. OWNERSHIP CHECK
                // ===============================
                string[] existingData = File.ReadAllLines(quizFile);

                string owner = existingData[0];

                if (owner != UserName)
                {
                    MessageBox.Show(
                        "You cannot add questions to someone else's quiz.",
                        "Access Denied",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // ===============================
                // 4. QUESTION NUMBER AUTO LOGIC
                // ===============================
                int questionNo = 1;

                if (!isNewQuiz)
                {
                    // Each question takes 7 lines:
                    // Q, A, B, C, D, Correct, blank separator
                    int questionBlockSize = 7;

                    questionNo = ((existingData.Length - 1) / questionBlockSize) + 1;
                }

                // ===============================
                // 5. GET QUESTION DATA
                // ===============================
                string question = Questiontxt.Text.Trim();
                string optA = optAtxt.Text.Trim();
                string optB = OptBtxt.Text.Trim();
                string optC = optCtxt.Text.Trim();
                string optD = optDtxt.Text.Trim();
                string correct = Correctopttxt.Text.Trim();

                if (string.IsNullOrEmpty(question))
                {
                    MessageBox.Show("Question cannot be empty.");
                    return;
                }

                // ===============================
                // 6. APPEND QUESTION TO FILE
                // ===============================
                string[] questionData =
                {
            "Q" + questionNo,
            question,
            optA,
            optB,
            optC,
            optD,
            correct,
            "-----"
        };

                File.AppendAllLines(quizFile, questionData);

                // ===============================
                // 7. SUCCESS MESSAGE
                // ===============================
                MessageBox.Show(
                    $"Question {questionNo} added successfully to Quiz {quizNo}",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // ===============================
                // 8. CLEAR FIELDS
                // ===============================
                Questiontxt.Clear();
                optAtxt.Clear();
                OptBtxt.Clear();
                optCtxt.Clear();
                optDtxt.Clear();
                Correctopttxt.Clear();
                quiznotxt.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CreateQuiz_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }

}
