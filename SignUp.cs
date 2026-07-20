using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace QUIZ_MANAGMENT_SYSTEM
{
    public partial class SignUp : Form
    {
        string UserType;

        public SignUp(string selectedUserType)
        {
            InitializeComponent();
            UserType = selectedUserType;
        }

        private void SignUp_Load(object sender, EventArgs e)
        {

        }

        private string HashPassword(string password)      // Function to hash password using SHA256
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

        private void registerBtn_Click(object sender, EventArgs e)
        {
            string FirstName = firstNameInp.Text.Trim();
            string LastName = lastNameInp.Text.Trim();
            string FullName = FirstName + " " + LastName;
            string UserName = userNameInp.Text.Trim();
            string Password = passwordInp.Text;
            string ConfirmPassword = confirmPass.Text;
            string Phone = phoneInp.Text.Trim();
            string Email = E_mail_Inp.Text.Trim();
            string Gender = "";
            if (Password != ConfirmPassword)           // Password validation
            {
                MessageBox.Show(
                    "Password and Confirm Password do not match.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }
            if (radioButton1.Checked)           // Gender selection
            {
                Gender = radioButton1.Text;
            }
            else if (radioButton2.Checked)
            {
                Gender = radioButton2.Text;
            }
            if (string.IsNullOrEmpty(FirstName) || string.IsNullOrEmpty(LastName) || string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(Phone) || string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Gender))
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                string folderPath = Path.Combine(Application.StartupPath, "Users", UserType, UserName);        // Create Users folder
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                string filePath = Path.Combine(folderPath, UserName + ".txt");         // Username file
                if (File.Exists(filePath))               // Check if username already exists
                {
                    MessageBox.Show("Username already exists. Please choose another username.", "Username Taken", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string HashedPassword = HashPassword(Password);          // Hash password before saving
                string[] userData = {FullName, UserName, HashedPassword, Phone, Email, Gender, UserType};        // Save user data
                File.WriteAllLines(filePath, userData);
                MessageBox.Show("Account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                firstNameInp.Text = "";         // Clear fields
                lastNameInp.Text = "";
                userNameInp.Text = "";
                passwordInp.Text = "";
                confirmPass.Text = "";
                phoneInp.Text = "";
                E_mail_Inp.Text = "";
                radioButton1.Checked = false;
                radioButton2.Checked = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
            WelcomePage back = new WelcomePage();
            back.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void passwordInp_TextChanged(object sender, EventArgs e)
        {

        }
    }
}