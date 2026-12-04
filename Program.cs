using System;
using System.Windows.Forms;
using Cinema.Data;
using Cinema.Forms;

namespace Cinema
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Database.Initialize();           // создаём БД и таблицы
            Application.Run(new LoginForm()); // стартуем с авторизации
        }
    }
}