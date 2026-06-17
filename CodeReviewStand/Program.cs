using System;
using System.Windows.Forms;

namespace CodeReviewStand
{
    internal static class Program
    {
        public static DatabaseService Db = new DatabaseService();
        public static int CurrentUserId = 0;
        public static string CurrentUserRole = "";
        public static string CurrentUserLogin = "";

        [STAThread]
        static void Main()
        {
            Db.InitializeDatabase();
            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm());
        }
    }
}