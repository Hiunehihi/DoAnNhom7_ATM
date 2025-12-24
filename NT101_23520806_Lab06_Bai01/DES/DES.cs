using System;
using System.Text;
using System.Windows.Forms;
using System.Linq;

namespace Lab06_Encryption.Bai04
{
    public partial class DES : Form
    {
        public DES()
        {
            InitializeComponent();
            Mode_Changed(null, null); // Khởi tạo trạng thái ban đầu
        }

        // Ẩn/Hiện ô nhập IV tuỳ theo mode
        private void Mode_Changed(object sender, EventArgs e)
        {
            if (radioECB.Checked)
            {
                txtIV.Enabled = false;
                txtIV.Text = "";
            }
            else // CBC
            {
                txtIV.Enabled = true;
            }
        }

        // Hàm tiện ích chuyển Hex String sang Byte Array
        private byte[] HexToBytes(string hex)
        {
            hex = hex.Replace(" ", "").Trim();
            if (hex.Length % 2 != 0) throw new Exception("Invalid Hex String Length");
            return Enumerable.Range(0, hex.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                             .ToArray();
        }

        private void btnAction_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy Key
                byte[] key;
                if (txtKey.Text.Length == 8) // ASCII Key (8 chars)
                {
                    key = Encoding.UTF8.GetBytes(txtKey.Text);
                }
                else // Giả sử người dùng nhập Hex nếu không phải 8 chars
                {
                    key = HexToBytes(txtKey.Text);
                }

                if (key.Length != 8)
                {
                    MessageBox.Show("Key must be 8 bytes (64 bits)!");
                    return;
                }

                // 2. Lấy Mode và IV
                string mode = radioECB.Checked ? "ECB" : "CBC";
                byte[] iv = null;

                if (mode == "CBC")
                {
                    if (string.IsNullOrWhiteSpace(txtIV.Text))
                    {
                        if (radioDecrypt.Checked)
                        {
                            MessageBox.Show("IV is required for Decryption in CBC mode!");
                            return;
                        }
                        // Nếu Encrypt mà không có IV -> Tự sinh
                        iv = DesLogic.GenerateRandomIV();
                        txtIV.Text = BitConverter.ToString(iv).Replace("-", "");
                    }
                    else
                    {
                        iv = HexToBytes(txtIV.Text);
                        if (iv.Length != 8) throw new Exception("IV must be 8 bytes!");
                    }
                }

                // 3. Thực hiện
                if (radioEncrypt.Checked)
                {
                    // Encrypt: Input là String -> Output là Hex
                    byte[] plaintext = Encoding.UTF8.GetBytes(txtInput.Text);
                    byte[] ciphertext = DesLogic.Encrypt(plaintext, key, mode, iv);
                    txtOutput.Text = BitConverter.ToString(ciphertext).Replace("-", " ");
                }
                else
                {
                    // Decrypt: Input là Hex -> Output là String
                    byte[] ciphertext = HexToBytes(txtInput.Text);
                    byte[] plaintext = DesLogic.Decrypt(ciphertext, key, mode, iv);
                    txtOutput.Text = Encoding.UTF8.GetString(plaintext);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void grpConfig_Enter(object sender, EventArgs e)
        {

        }
    }
}