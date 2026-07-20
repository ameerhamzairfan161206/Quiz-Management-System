using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace QUIZ_MANAGMENT_SYSTEM
{
    public partial class Login : Form
    {
        public string UserName;
        string UserType;

        public Login(string selectedUserType)
        {
            InitializeComponent();
            UserType = selectedUserType;
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        // Same hashing method used during signup
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha256.ComputeHash(bytes);

                StringBuilder builder = new StringBuilder();

                foreach (byte b in hash)
                {
                    builder.Append(b.ToString("x2"));
                }

                return builder.ToString();
            }
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            UserName = LoginUserName.Text.Trim();
            string Password = LoginPassword.Text;

            try
            {
                string folderPath = Path.Combine(Application.StartupPath, "Users", UserType);

                string filePath = Path.Combine(folderPath, UserName, UserName + ".txt");

                // Username does not exist
                if (!File.Exists(filePath))
                {
                    MessageBox.Show(
                        "Username does not exist. Please sign up first.",
                        "User Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    LoginUserName.Text = "";
                    LoginPassword.Text = "";

                    return;
                }

                // Read user file
                string[] userData = File.ReadAllLines(filePath);

                if (userData.Length < 7)
                {
                    MessageBox.Show(
                        "User file is corrupted.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                string FullName = userData[0];
                string StoredHash = userData[2];

                // Hash entered password
                string EnteredHash = HashPassword(Password);

                // Password check
                if (EnteredHash != StoredHash)
                {
                    MessageBox.Show(
                        "Incorrect password.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    LoginPassword.Text = "";
                    return;
                }

                // Successful login
                MessageBox.Show(
                    $"Hello, {FullName}! You have successfully logged in.",
                    "Login Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                if (UserType == "Teacher")
                {
                    Teacher teacherForm = new Teacher(UserName);
                    teacherForm.Show();
                    this.Hide();
                }
                else if (UserType == "Student")
                {
                    Student studentForm = new Student(UserName);
                    studentForm.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            // Clear fields
            LoginUserName.Text = "";
            LoginPassword.Text = "";
        }

        private void back_Click(object sender, EventArgs e)
        {
            this.Close();

            WelcomePage back = new WelcomePage();
            back.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}