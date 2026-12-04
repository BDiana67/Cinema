using System;
using System.Windows.Forms;
using Cinema.Data;

namespace Cinema.Forms
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            string from = dtpFrom.Value.ToString("yyyy-MM-dd") + " 00:00";
            string to = dtpTo.Value.ToString("yyyy-MM-dd") + " 23:59";

            // ИСПРАВЛЕНО: добавили условие AND t.IsReturned = 0
            var dt = Database.Query(@"
        SELECT m.Title AS Фильм,
               h.Name AS Зал,
               s.StartTime AS Сеанс,
               s.Price AS Цена,
               COUNT(t.Id) AS Продано,
               (s.Price * COUNT(t.Id)) AS Выручка
        FROM Tickets t
        JOIN Sessions s ON s.Id = t.SessionId
        JOIN Movies m ON m.Id = s.MovieId
        JOIN Halls h ON h.Id = s.HallId
        WHERE t.PurchaseTime BETWEEN @f AND @t
          AND t.IsReturned = 0  -- Учитываем только невозвращенные билеты
        GROUP BY s.Id
        ORDER BY s.StartTime",
                Database.P("@f", from), Database.P("@t", to));

            dgvReport.DataSource = dt;

            double total = 0;
            foreach (System.Data.DataRow r in dt.Rows)
                total += Convert.ToDouble(r["Выручка"]);

            lblTotal.Text = $"Итого выручка: {total:0.##} руб.";
        }
    }
}