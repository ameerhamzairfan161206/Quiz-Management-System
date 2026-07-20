using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace QUIZ_MANAGMENT_SYSTEM
{
    public partial class QuizAttempt : Form
    {
        string UserName;
        string Subject;
        int QuizNo;

        int QuestionNo;
        int MaxQuestions;
        int Score;

        List<char> Answers;
        List<char> CorrectAnswers;

        string quizFilePath;

        public QuizAttempt(string username, string subject, int quizno)
        {
            InitializeComponent();

            UserName = username;
            Subject = subject;
            QuizNo = quizno;

            QuestionNo = 1;
            Score = 0;

            Answers = new List<char>();
            CorrectAnswers = new List<char>();

            quizFilePath = FindQuizFile();

            if (string.IsNullOrEmpty(quizFilePath) || !File.Exists(quizFilePath))
            {
                MessageBox.Show("Quiz file not found.");
                this.Close();
                return;
            }

            LoadQuizFromFile();
            LoadQuestion(QuestionNo);
        }

        // ============================
        // FIND QUIZ FILE
        // ============================
        private string FindQuizFile()
        {
            string basePath = Path.Combine(Application.StartupPath, "Users", "Teacher");

            if (!Directory.Exists(basePath))
                return null;

            foreach (string teacherFolder in Directory.GetDirectories(basePath))
            {
                foreach (string subjectFolder in Directory.GetDirectories(teacherFolder))
                {
                    if (Path.GetFileName(subjectFolder) != Subject)
                        continue;

                    string file = Path.Combine(subjectFolder, $"Quiz{QuizNo}.txt");

                    if (File.Exists(file))
                        return file;
                }
            }

            return null;
        }

        // ============================
        // LOAD QUIZ (9-LINE FORMAT FIXED)
        // ============================
        private void LoadQuizFromFile()
        {
            string[] lines = File.ReadAllLines(quizFilePath);

            // Each question = 9 lines
            MaxQuestions = lines.Length / 9;

            for (int i = 0; i <= MaxQuestions; i++)
            {
                Answers.Add('\0');
                CorrectAnswers.Add('\0');
            }

            int index = 1;

            for (int i = 0; i < lines.Length; i += 9)
            {
                if (i + 7 >= lines.Length)
                    break;

                string correct = lines[i + 7];

                CorrectAnswers[index] =
                    string.IsNullOrEmpty(correct) ? '\0' : correct[0];

                index++;
            }
        }

        // ============================
        // LOAD QUESTION (FIXED INDEXING)
        // ============================
        private void LoadQuestion(int questionNumber)
        {
            string[] lines = File.ReadAllLines(quizFilePath);

            int startIndex = (questionNumber - 1) * 9;

            if (startIndex + 7 >= lines.Length)
                return;

            QuestionLabelTxt.Text = lines[startIndex + 2];

            rbA.Text = lines[startIndex + 3];
            rbB.Text = lines[startIndex + 4];
            rbC.Text = lines[startIndex + 5];
            rbD.Text = lines[startIndex + 6];

            // restore previous answer
            rbA.Checked = Answers[questionNumber] == 'A';
            rbB.Checked = Answers[questionNumber] == 'B';
            rbC.Checked = Answers[questionNumber] == 'C';
            rbD.Checked = Answers[questionNumber] == 'D';

            PreviousBtn.Enabled = (questionNumber > 1);
            NextBtn.Enabled = (questionNumber < MaxQuestions);
            SubmitBtn.Enabled = (questionNumber == MaxQuestions);
        }

        // ============================
        // OPTION SELECTION
        // ============================
        private void rbA_CheckedChanged(object sender, EventArgs e)
        {
            if (rbA.Checked && QuestionNo < Answers.Count)
                Answers[QuestionNo] = 'A';
        }

        private void rbB_CheckedChanged(object sender, EventArgs e)
        {
            if (rbB.Checked && QuestionNo < Answers.Count)
                Answers[QuestionNo] = 'B';
        }

        private void rbC_CheckedChanged(object sender, EventArgs e)
        {
            if (rbC.Checked && QuestionNo < Answers.Count)
                Answers[QuestionNo] = 'C';
        }

        private void rbD_CheckedChanged(object sender, EventArgs e)
        {
            if (rbD.Checked && QuestionNo < Answers.Count)
                Answers[QuestionNo] = 'D';
        }

        // ============================
        // NAVIGATION
        // ============================
        private void PreviousBtn_Click(object sender, EventArgs e)
        {
            if (QuestionNo > 1)
            {
                QuestionNo--;
                LoadQuestion(QuestionNo);
            }
        }

        private void NextBtn_Click(object sender, EventArgs e)
        {
            if (QuestionNo < MaxQuestions)
            {
                QuestionNo++;
                LoadQuestion(QuestionNo);
            }
        }

        // ============================
        // SUBMIT QUIZ
        // ============================
        private void SubmitBtn_Click(object sender, EventArgs e)
        {
            Score = 0;

            for (int i = 1; i <= MaxQuestions; i++)
            {
                if (Answers[i] == CorrectAnswers[i])
                    Score++;
            }

            double percentage =
                (MaxQuestions == 0)
                ? 0
                : (Score * 100.0 / MaxQuestions);

            string resultFolder = Path.Combine(
                Application.StartupPath,
                "Users",
                "Results",
                UserName
            );

            if (!Directory.Exists(resultFolder))
                Directory.CreateDirectory(resultFolder);

            string resultFile = Path.Combine(
                resultFolder,
                $"{Subject}_Quiz{QuizNo}.txt"
            );

            string[] resultData =
            {
                Subject,
                QuizNo.ToString(),
                Score.ToString(),
                MaxQuestions.ToString(),
                percentage.ToString("0.00")
            };

            File.WriteAllLines(resultFile, resultData);

            MessageBox.Show(
                $"Quiz Submitted!\n\nScore: {Score}/{MaxQuestions}");

            Student studentForm = new Student(UserName);
            studentForm.Show();

            this.Close();
        }

        private void QuestionLabelTxt_Click(object sender, EventArgs e) { }

        private void QuizAttempt_Load(object sender, EventArgs e)
        {

        }
    }
}