using System;
using System.Windows.Forms;
using Cinema.Data;

namespace Cinema.Forms
{
    public partial class MoviesForm : Form
    {
        public MoviesForm()
        {
            InitializeComponent();
            LoadMovies();
        }

        private void LoadMovies()
        {
            dgvMovies.DataSource = Database.Query("SELECT * FROM Movies ORDER BY Id");
            dgvMovies.Columns["Id"].Visible = false; // скрыть Id
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            Database.Execute(
                "INSERT INTO Movies (Title, Genre, Duration, AgeRating) VALUES (@t,@g,@d,@a)",
                Database.P("@t", txtTitle.Text.Trim()),
                Database.P("@g", txtGenre.Text.Trim()),
                Database.P("@d", int.Parse(txtDuration.Text)),
                Database.P("@a", txtAge.Text.Trim()));
            LoadMovies();
            ClearInputs();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvMovies.CurrentRow == null) { MessageBox.Show("Выберите фильм."); return; }
            if (!ValidateInput()) return;

            int id = Convert.ToInt32(dgvMovies.CurrentRow.Cells["Id"].Value);
            Database.Execute(
                "UPDATE Movies SET Title=@t, Genre=@g, Duration=@d, AgeRating=@a WHERE Id=@id",
                Database.P("@t", txtTitle.Text.Trim()),
                Database.P("@g", txtGenre.Text.Trim()),
                Database.P("@d", int.Parse(txtDuration.Text)),
                Database.P("@a", txtAge.Text.Trim()),
                Database.P("@id", id));
            LoadMovies();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMovies.CurrentRow == null) { MessageBox.Show("Выберите фильм."); return; }
            int id = Convert.ToInt32(dgvMovies.CurrentRow.Cells["Id"].Value);
            string movieTitle = dgvMovies.CurrentRow.Cells["Title"].Value.ToString(); 

            // 1. Проверяем, есть ли сеансы
            long sessionsCount = (long)Database.Scalar(
                "SELECT COUNT(*) FROM Sessions WHERE MovieId=@id", Database.P("@id", id));

            // 2. Если сеансы есть — спрашиваем разрешение
            if (sessionsCount > 0)
            {
                var result = MessageBox.Show(
                    $"На фильм \"{movieTitle}\" назначено сеансов: {sessionsCount}. При удалении фильма будут удалены ВСЕ его сеансы и проданные билеты!\n\nВы уверены, что хотите продолжить?",
                    "Внимание!",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.No) return; // Если нажали "Нет" - выходим
            }

            else
            {
                if (MessageBox.Show($"Удалить фильм \"{movieTitle}\"?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.No)
                    return;
            }

            try
            {
                Database.Execute(@"
            DELETE FROM Tickets 
            WHERE SessionId IN (SELECT Id FROM Sessions WHERE MovieId=@id)",
                    Database.P("@id", id));

                Database.Execute("DELETE FROM Sessions WHERE MovieId=@id", Database.P("@id", id));
                Database.Execute("DELETE FROM Movies WHERE Id=@id", Database.P("@id", id));

                LoadMovies(); // Обновляем таблицу
                MessageBox.Show("Фильм успешно удален.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка при удалении: " + ex.Message);
            }
        }

        private bool ValidateInput()
        {
            if (txtTitle.Text.Trim() == "")
            { MessageBox.Show("Введите название фильма."); return false; }
            if (!int.TryParse(txtDuration.Text, out int d) || d <= 0)
            { MessageBox.Show("Длительность должна быть положительным числом."); return false; }
            return true;
        }

        private void ClearInputs()
        {
            txtTitle.Clear(); txtGenre.Clear(); txtDuration.Clear(); txtAge.Clear();
        }
    }
}