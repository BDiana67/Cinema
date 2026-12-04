using System;
using System.Data;
using System.Windows.Forms;
using Cinema.Data;

namespace Cinema.Forms
{
    public partial class SessionsForm : Form
    {
        public SessionsForm()
        {
            InitializeComponent();
            LoadCombos();
            LoadSessions();
        }

        private void LoadCombos()
        {
            cmbMovie.DataSource = Database.Query("SELECT Id, Title FROM Movies ORDER BY Title");
            cmbMovie.DisplayMember = "Title";
            cmbMovie.ValueMember = "Id";

            cmbHall.DataSource = Database.Query("SELECT Id, Name FROM Halls ORDER BY Name");
            cmbHall.DisplayMember = "Name";
            cmbHall.ValueMember = "Id";
        }

        private void LoadSessions()
        {
            dgvSessions.DataSource = Database.Query(@"
                SELECT s.Id, m.Title AS Фильм, h.Name AS Зал,
                       s.StartTime AS Начало, s.Price AS Цена
                FROM Sessions s
                JOIN Movies m ON m.Id = s.MovieId
                JOIN Halls h ON h.Id = s.HallId
                ORDER BY s.StartTime DESC");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbMovie.SelectedValue == null || cmbHall.SelectedValue == null)
            { MessageBox.Show("Выберите фильм и зал."); return; }
            if (!double.TryParse(txtPrice.Text, out double price) || price <= 0)
            { MessageBox.Show("Некорректная цена."); return; }

            // Просто берем всё из DateTimePicker (и дату, и время)
            string startTime = dtpStart.Value.ToString("yyyy-MM-dd HH:mm");

            Database.Execute(
                "INSERT INTO Sessions (MovieId, HallId, StartTime, Price) VALUES (@m,@h,@t,@p)",
                Database.P("@m", cmbMovie.SelectedValue),
                Database.P("@h", cmbHall.SelectedValue),
                Database.P("@t", startTime),
                Database.P("@p", price));

            LoadSessions();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSessions.CurrentRow == null) { MessageBox.Show("Выберите сеанс."); return; }
            int id = Convert.ToInt32(dgvSessions.CurrentRow.Cells["Id"].Value);

            // Узнаем, сколько билетов уже продано на этот сеанс
            long ticketsCount = (long)Database.Scalar(
                "SELECT COUNT(*) FROM Tickets WHERE SessionId=@id", Database.P("@id", id));

            // Если билеты есть, спрашиваем разрешение
            if (ticketsCount > 0)
            {
                var result = MessageBox.Show(
                    $"На этот сеанс уже продано билетов: {ticketsCount}. При удалении сеанса все эти билеты будут аннулированы (удалены). Вы уверены?",
                    "Внимание!",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.No) return; // Если передумал - выходим

                // Удаляем сначала билеты
                Database.Execute("DELETE FROM Tickets WHERE SessionId=@id", Database.P("@id", id));
            }

            // Теперь удаляем сам сеанс
            Database.Execute("DELETE FROM Sessions WHERE Id=@id", Database.P("@id", id));
            LoadSessions(); // Обновляем таблицу
        }
    }
}