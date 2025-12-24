using System;
using System.Windows.Forms;

namespace Lab06_Encryption
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Chạy MainForm
            Application.Run(new MainForm());
        }
    }
}