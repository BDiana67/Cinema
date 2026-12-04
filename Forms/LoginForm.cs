using Cinema.Forms;
using Cinema.Data;
using System;
using System.Windows.Forms;

namespace Cinema.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (login == "" || password == "")
            {
                MessageBox.Show("Введите логин и пароль.");
                return;
            }

            var table = Database.Query(
                "SELECT Id, Login, Role FROM Users WHERE Login=@l AND Password=@p",
                Database.P("@l", login), Database.P("@p", password));

            if (table.Rows.Count == 0)
            {
                MessageBox.Show("Неверный логин или пароль.");
                return;
            }

            string role = table.Rows[0]["Role"].ToString();
            this.Hide();
            var main = new MainForm(login, role);
            main.ShowDialog();
            this.Close();
        }
    }
}