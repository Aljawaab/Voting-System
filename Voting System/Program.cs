using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Voting_System
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Initialize database and seed default data
            DatabaseHelper.InitializeDatabase();
            DatabaseHelper.SeedCandidates();
            DatabaseHelper.SeedDefaultAdmin(); // This creates the admin account

            Application.Run(new Form1()); // or your main login form
        }
    }
}
