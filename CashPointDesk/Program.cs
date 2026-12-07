using System;
using System.Windows.Forms;
using CashPointDesk.Infrastructure;

namespace CashPointDesk
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Db.Init();

            using (var login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK) return;
            }

            System.Windows.Forms.Application.Run(new MainForm());
        }
    }
}