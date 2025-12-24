using System;
using System.IO;
using System.Windows.Forms;

namespace Lab06_Encryption.Bai03
{
    public partial class Vigenere : Form
    {
        public Vigenere()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    txtInput.Text = File.ReadAllText(ofd.FileName, System.Text.Encoding.UTF8);
                    txtOutput.Clear();
                    lblStatus.Text = "Ready.";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error reading file: " + ex.Message);
                }
            }
        }

        private void btnSolve_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInput.Text))
            {
                MessageBox.Show("Please load ciphertext first.");
                return;
            }

            lblStatus.Text = "Analyzing Key Length...";
            Application.DoEvents();

            // 1. Tìm độ dài khóa
            int estimatedLen = VigenereLogic.FindKeyLength(txtInput.Text);

            lblStatus.Text = $"Found Length: {estimatedLen}. Finding Key...";
            Application.DoEvents();

            // 2. Tìm khóa
            string foundKey = VigenereLogic.FindKey(txtInput.Text, estimatedLen);

            lblStatus.Text = $"Key: {foundKey}. Decrypting...";
            Application.DoEvents();

            // 3. Giải mã
            string plaintext = VigenereLogic.Decrypt(txtInput.Text, foundKey);

            // Hiển thị kết quả
            txtOutput.Text = $"[ESTIMATED KEY]: {foundKey} (Length: {estimatedLen})\r\n\r\n[PLAINTEXT]:\r\n{plaintext}";
            lblStatus.Text = "Done.";
        }

        private void Vigenere_Load(object sender, EventArgs e)
        {

        }
    }
}