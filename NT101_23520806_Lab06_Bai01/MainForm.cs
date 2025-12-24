using System;
using System.Windows.Forms;

using Lab06_Encryption.Bai03;
using Lab06_Encryption.Bai04;
using Lab06_Encryption.Bai05;

namespace Lab06_Encryption
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        // Hàm helper: Ẩn MainForm -> Hiện TaskForm -> Hiện lại MainForm khi xong
        private void OpenTask(Form taskForm)
        {
            this.Hide();
            taskForm.ShowDialog();
            this.Show();
        }


        private void btnTask3_Click(object sender, EventArgs e)
        {
            OpenTask(new Vigenere());
        }

        private void btnTask4_Click(object sender, EventArgs e)
        {
            OpenTask(new DES());
        }

        private void btnTask5_Click(object sender, EventArgs e)
        {
            // Đã kích hoạt Task 5 (AES)
            OpenTask(new AES());
        }
    }
}