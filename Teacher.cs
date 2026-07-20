using System;
using System.Windows.Forms;
namespace QUIZ_MANAGMENT_SYSTEM
{
    public partial class Teacher : Form
    {
        string UserName;
        public Teacher(string username)
        {
            InitializeComponent();
            UserName = username;
        }

        private void button1_Click(object sender, EventArgs e)//Add question button
        {
            CreateQuiz add = new CreateQuiz(UserName);
            add.Show();
            this.Hide();
        }

        private void Logoutbtn_Click(object sender, EventArgs e)
        {
            this.Close();
            WelcomePage welcomepageform = new WelcomePage();
            welcomepageform.Show();
        }

        private void Teacher_Load(object sender, EventArgs e)
        {

        }

        private void Teacher_Load_1(object sender, EventArgs e)
        {

        }
    }
}
