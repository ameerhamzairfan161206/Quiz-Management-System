using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace QUIZ_MANAGMENT_SYSTEM
{
    public partial class WelcomePage : Form
    {
        public string selectedUserType;

        public WelcomePage()
        {
            InitializeComponent();
        }

        private void UserType_Selection_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedUserType = ComboBox.Text;
        }

        private void BtnSignUp_Click(object sender, EventArgs e)
        {
            if (ComboBox.Text == "")
            {
                MessageBox.Show("Please select User Type first!");
                return;
            }
            var SignUp = new SignUp(selectedUserType);
            SignUp.Show();
            this.Hide();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (ComboBox.Text == "")
            {
                MessageBox.Show("Please select User Type first!");
                return;
            }
            var Login = new Login(selectedUserType);
            Login.Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
