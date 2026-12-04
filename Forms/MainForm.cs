using Cinema.Forms;
using System;
using System.Windows.Forms;

namespace Cinema.Forms
{
    public partial class MainForm : Form
    {
        private readonly string _login;
        private readonly string _role;

        public MainForm(string login, string role)
        {
            InitializeComponent();
            _login = login;
            _role = role;
            lblUser.Text = $"Вы вошли как: {login} ({role})";
            if (role == "Cash")
            {
                // Кассир не может управлять фильмами и сеансами, ему доступна только продажа и отчёты
                btnMovies.Visible = false;
                btnSessions.Visible = false;
                // Оставляем кнопку btnTickets (Продажа) и btnReports (Отчёт)
            }
        }

        private void btnMovies_Click(object sender, EventArgs e)
        {
            new MoviesForm().ShowDialog();
        }

        private void btnSessions_Click(object sender, EventArgs e)
        {
            new SessionsForm().ShowDialog();
        }

        private void btnTickets_Click(object sender, EventArgs e)
        {
            new TicketsForm().ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            new ReportsForm().ShowDialog();
        }
    }
}