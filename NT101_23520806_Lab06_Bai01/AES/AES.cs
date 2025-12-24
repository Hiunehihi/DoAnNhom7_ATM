using System;
using System.Text;
using System.Windows.Forms;
using System.Linq;

namespace Lab06_Encryption.Bai05
{
    public partial class AES : Form
    {
        public AES()
        {
            InitializeComponent();
            Mode_Changed(null, null);
        }

        private void Mode_Changed(object sender, EventArgs e)
        {
            if (radioECB.Checked)
            {
                txtIV.Enabled = false;
                txtIV.Text = "";
            }
            else
            {
                txtIV.Enabled = true;
            }
        }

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
                // 1. Validate Key (16 bytes = 128 bits)
                byte[] key;
                string keyText = txtKey.Text;
                if (keyText.Length == 16) // ASCII
                {
                    key = Encoding.UTF8.GetBytes(keyText);
                }
                else // Try Hex
                {
                    // Nếu nhập hex 32 ký tự (16 byte)
                    try { key = HexToBytes(keyText); }
                    catch { throw new Exception("Key phải là 16 ký tự text hoặc 32 ký tự hex!"); }
                }

                if (key.Length != 16)
                {
                    MessageBox.Show("AES-128 yêu cầu key dài đúng 16 byte (128 bit).");
                    return;
                }

                // 2. Setup IV
                string mode = radioECB.Checked ? "ECB" : "CBC";
                byte[] iv = null;
                if (mode == "CBC")
                {
                    if (string.IsNullOrWhiteSpace(txtIV.Text))
                    {
                        if (radioDecrypt.Checked)
                        {
                            MessageBox.Show("Cần IV để giải mã CBC!");
                            return;
                        }
                        iv = AesLogic.GenerateRandomIV();
                        txtIV.Text = BitConverter.ToString(iv).Replace("-", "");
                    }
                    else
                    {
                        iv = HexToBytes(txtIV.Text);
                        if (iv.Length != 16) throw new Exception("IV của AES phải là 16 byte!");
                    }
                }

                // 3. Process
                if (radioEncrypt.Checked)
                {
                    byte[] plaintext = Encoding.UTF8.GetBytes(txtInput.Text);
                    byte[] ciphertext = AesLogic.Encrypt(plaintext, key, mode, iv);
                    txtOutput.Text = BitConverter.ToString(ciphertext).Replace("-", " ");
                }
                else
                {
                    byte[] ciphertext = HexToBytes(txtInput.Text);
                    byte[] plaintext = AesLogic.Decrypt(ciphertext, key, mode, iv);
                    txtOutput.Text = Encoding.UTF8.GetString(plaintext);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}