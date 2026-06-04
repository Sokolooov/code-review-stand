using System;
using System.Windows.Forms;

namespace CodeReviewStand
{
    internal static class Program
    {
        public static DatabaseService Db = new DatabaseService();

        [STAThread]
        static void Main()
        {
            Db.InitializeDatabase();
            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm());
        }
    }
}