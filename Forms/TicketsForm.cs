using System;
using System.Data;
using System.Windows.Forms;
using Cinema.Data;

namespace Cinema.Forms
{
    public partial class TicketsForm : Form
    {
        private int _selectedSessionId;
        private int _rows;
        private int _seatsPerRow;
        private double _price;

        public TicketsForm()
        {
            InitializeComponent();
            LoadSessions();
        }

        private void LoadSessions()
        {
            var dt = Database.Query(@"
                SELECT s.Id,
                       m.Title || ' | ' || h.Name || ' | ' ||
                       s.StartTime || ' | ' || s.Price || ' руб.' AS Display
                FROM Sessions s
                JOIN Movies m ON m.Id = s.MovieId
                JOIN Halls h ON h.Id = s.HallId
                ORDER BY s.StartTime");

            cmbSession.DataSource = dt;
            cmbSession.DisplayMember = "Display";
            cmbSession.ValueMember = "Id";
        }

        private void BuildSeatGrid()
        {
            var dt = new DataTable();
            for (int c = 1; c <= _seatsPerRow; c++) dt.Columns.Add("Место " + c);

            // занятые места
            var sold = Database.Query(
                 "SELECT Row, Seat FROM Tickets WHERE SessionId=@id AND IsReturned=0",
                  Database.P("@id", _selectedSessionId));
            var soldSet = new System.Collections.Generic.HashSet<string>();
            foreach (DataRow r in sold.Rows)
                soldSet.Add($"{r["Row"]}_{r["Seat"]}");

            for (int r = 1; r <= _rows; r++)
            {
                var row = dt.NewRow();
                for (int c = 1; c <= _seatsPerRow; c++)
                    row[c - 1] = soldSet.Contains($"{r}_{c}") ? "X" : "свободно";
                dt.Rows.Add(row);
            }

            dgvSeats.DataSource = dt;
            dgvSeats.ReadOnly = true;
            dgvSeats.AllowUserToAddRows = false;
        }

        private void btnSell_Click(object sender, EventArgs e)
        {
            // (Вставьте внутрь btnSell_Click, до сохранения в базу)
            string ageRating = Database.Query("SELECT m.AgeRating FROM Sessions s JOIN Movies m ON m.Id=s.MovieId WHERE s.Id=@id", Database.P("@id", _selectedSessionId)).Rows[0]["AgeRating"].ToString();
            if (ageRating == "18+")
            {
                var confirm = MessageBox.Show("Фильм имеет рейтинг 18+. Вы подтверждаете, что покупателю есть 18 лет?", "Проверка возраста", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm == DialogResult.No) return; // Не продаем билет
            }
            if (_selectedSessionId == 0) { MessageBox.Show("Выберите сеанс."); return; }
            if (dgvSeats.CurrentCell == null) { MessageBox.Show("Выберите место в таблице."); return; }

            int row = dgvSeats.CurrentCell.RowIndex + 1;
            int seat = dgvSeats.CurrentCell.ColumnIndex + 1;

            if (dgvSeats.CurrentCell.Value?.ToString() == "X")
            { MessageBox.Show("Место уже занято."); return; }

            string customerName = txtCustomer.Text.Trim();
            if (customerName == "") { MessageBox.Show("Введите имя покупателя."); return; }

            Database.Execute(@"
        INSERT INTO Tickets (SessionId, Row, Seat, CustomerName, PurchaseTime, IsReturned)
        VALUES (@s,@r,@st,@cn,@t,0)",
                Database.P("@s", _selectedSessionId),
                Database.P("@r", row),
                Database.P("@st", seat),
                Database.P("@cn", customerName),
                Database.P("@t", DateTime.Now.ToString("yyyy-MM-dd HH:mm")));

            BuildSeatGrid();

            // чек
            string check = "==================================\n" +
                           "        КИНОТЕАТР CINEMA\n" +
                           "==================================\n" +
                           $"Фильм:     {cmbSession.Text.Split('|')[0].Trim()}\n" +
                           $"Зал:       {cmbSession.Text.Split('|')[1].Trim()}\n" +
                           $"Сеанс:     {cmbSession.Text.Split('|')[2].Trim()}\n" +
                           "----------------------------------\n" +
                           $"Покупатель: {customerName}\n" +
                           $"Ряд:       {row}\n" +
                           $"Место:     {seat}\n" +
                           $"ИТОГО:     {_price} руб.\n" +
                           "==================================\n" +
                           "   Спасибо за покупку!\n" +
                           "==================================";

            MessageBox.Show(check, "Ваш билет", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cmbSession_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cmbSession.SelectedValue == null) return;
            _selectedSessionId = Convert.ToInt32(cmbSession.SelectedValue);

            var s = Database.Query(@"
        SELECT s.Price, s.StartTime, h.Rows, h.SeatsPerRow
        FROM Sessions s
        JOIN Halls h ON h.Id = s.HallId
        WHERE s.Id=@id", Database.P("@id", _selectedSessionId));

            if (s.Rows.Count == 0) return;

            double basePrice = Convert.ToDouble(s.Rows[0]["Price"]);
            string startTime = s.Rows[0]["StartTime"].ToString();

            // Проверка на утренний сеанс
            DateTime sessionTime = DateTime.Parse(startTime);
            if (sessionTime.Hour < 12)
            {
                _price = basePrice * 0.8; // Скидка 20%
                lblInfo.Text = $"Утренний сеанс! Цена: {_price:0.##} руб. (Базовая: {basePrice}) | Рядов: {s.Rows[0]["Rows"]}, мест: {s.Rows[0]["SeatsPerRow"]}";
            }
            else
            {
                _price = basePrice;
                lblInfo.Text = $"Цена: {_price} руб. | Рядов: {s.Rows[0]["Rows"]}, мест: {s.Rows[0]["SeatsPerRow"]}";
            }

            _rows = Convert.ToInt32(s.Rows[0]["Rows"]);
            _seatsPerRow = Convert.ToInt32(s.Rows[0]["SeatsPerRow"]);
            BuildSeatGrid();
        }

        private void btnReturnTicket_Click(object sender, EventArgs e)
        {
            if (_selectedSessionId == 0) { MessageBox.Show("Выберите сеанс."); return; }
            if (dgvSeats.CurrentCell == null) { MessageBox.Show("Выберите занятое место (X) в сетке для возврата."); return; }

            int row = dgvSeats.CurrentCell.RowIndex + 1;
            int seat = dgvSeats.CurrentCell.ColumnIndex + 1;

            if (dgvSeats.CurrentCell.Value?.ToString() != "X")
            { MessageBox.Show("Это место не занято, возвращать нечего."); return; }

            // Ищем активный билет на это место
            var ticket = Database.Query(
                "SELECT Id, CustomerName FROM Tickets WHERE SessionId=@s AND Row=@r AND Seat=@st AND IsReturned=0",
                Database.P("@s", _selectedSessionId), Database.P("@r", row), Database.P("@st", seat));

            if (ticket.Rows.Count == 0) { MessageBox.Show("Билет не найден в базе (возможно, уже возвращен)."); return; }

            string customer = ticket.Rows[0]["CustomerName"].ToString();
            int ticketId = Convert.ToInt32(ticket.Rows[0]["Id"]);

            if (MessageBox.Show($"Вернуть билет на имя {customer}? (Ряд {row}, место {seat})", "Возврат", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Database.Execute("UPDATE Tickets SET IsReturned=1 WHERE Id=@id", Database.P("@id", ticketId));
                MessageBox.Show("Билет успешно возвращен.");
                BuildSeatGrid(); // Обновляем сетку, место снова станет "Свободно"
            }
        }
    }
}