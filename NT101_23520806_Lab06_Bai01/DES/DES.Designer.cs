namespace Lab06_Encryption.Bai04
{
    partial class DES
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            grpConfig = new GroupBox();
            txtIV = new TextBox();
            lblIV = new Label();
            radioCBC = new RadioButton();
            radioECB = new RadioButton();
            txtKey = new TextBox();
            lblKey = new Label();
            grpInput = new GroupBox();
            txtInput = new TextBox();
            btnAction = new Button();
            grpOutput = new GroupBox();
            txtOutput = new TextBox();
            radioEncrypt = new RadioButton();
            radioDecrypt = new RadioButton();
            grpAction = new GroupBox();
            grpConfig.SuspendLayout();
            grpInput.SuspendLayout();
            grpOutput.SuspendLayout();
            grpAction.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkGreen;
            lblTitle.Location = new Point(20, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(269, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "DES (ECB & CBC Modes)";
            // 
            // grpConfig
            // 
            grpConfig.Controls.Add(txtIV);
            grpConfig.Controls.Add(lblIV);
            grpConfig.Controls.Add(radioCBC);
            grpConfig.Controls.Add(radioECB);
            grpConfig.Controls.Add(txtKey);
            grpConfig.Controls.Add(lblKey);
            grpConfig.Location = new Point(20, 50);
            grpConfig.Name = "grpConfig";
            grpConfig.Size = new Size(760, 80);
            grpConfig.TabIndex = 1;
            grpConfig.TabStop = false;
            grpConfig.Text = "Configuration";
            grpConfig.Enter += grpConfig_Enter;
            // 
            // txtIV
            // 
            txtIV.Location = new Point(520, 30);
            txtIV.Name = "txtIV";
            txtIV.Size = new Size(200, 27);
            txtIV.TabIndex = 5;
            // 
            // lblIV
            // 
            lblIV.AutoSize = true;
            lblIV.Location = new Point(450, 33);
            lblIV.Name = "lblIV";
            lblIV.Size = new Size(65, 20);
            lblIV.TabIndex = 4;
            lblIV.Text = "IV (Hex):";
            // 
            // radioCBC
            // 
            radioCBC.AutoSize = true;
            radioCBC.Checked = true;
            radioCBC.Location = new Point(360, 31);
            radioCBC.Name = "radioCBC";
            radioCBC.Size = new Size(57, 24);
            radioCBC.TabIndex = 3;
            radioCBC.TabStop = true;
            radioCBC.Text = "CBC";
            radioCBC.UseVisualStyleBackColor = true;
            radioCBC.CheckedChanged += Mode_Changed;
            // 
            // radioECB
            // 
            radioECB.AutoSize = true;
            radioECB.Location = new Point(290, 31);
            radioECB.Name = "radioECB";
            radioECB.Size = new Size(56, 24);
            radioECB.TabIndex = 2;
            radioECB.Text = "ECB";
            radioECB.UseVisualStyleBackColor = true;
            radioECB.CheckedChanged += Mode_Changed;
            // 
            // txtKey
            // 
            txtKey.Location = new Point(70, 30);
            txtKey.Name = "txtKey";
            txtKey.Size = new Size(200, 27);
            txtKey.TabIndex = 1;
            txtKey.Text = "12345678";
            // 
            // lblKey
            // 
            lblKey.AutoSize = true;
            lblKey.Location = new Point(10, 33);
            lblKey.Name = "lblKey";
            lblKey.Size = new Size(58, 20);
            lblKey.TabIndex = 0;
            lblKey.Text = "Key (8):";
            // 
            // grpInput
            // 
            grpInput.Controls.Add(txtInput);
            grpInput.Location = new Point(20, 140);
            grpInput.Name = "grpInput";
            grpInput.Size = new Size(760, 150);
            grpInput.TabIndex = 2;
            grpInput.TabStop = false;
            grpInput.Text = "Input (Plaintext for Encrypt / Hex for Decrypt)";
            // 
            // txtInput
            // 
            txtInput.Location = new Point(10, 26);
            txtInput.Multiline = true;
            txtInput.Name = "txtInput";
            txtInput.ScrollBars = ScrollBars.Vertical;
            txtInput.Size = new Size(740, 110);
            txtInput.TabIndex = 0;
            // 
            // btnAction
            // 
            btnAction.BackColor = Color.PaleGreen;
            btnAction.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAction.Location = new Point(250, 20);
            btnAction.Name = "btnAction";
            btnAction.Size = new Size(200, 35);
            btnAction.TabIndex = 3;
            btnAction.Text = "EXECUTE";
            btnAction.UseVisualStyleBackColor = false;
            btnAction.Click += btnAction_Click;
            // 
            // grpOutput
            // 
            grpOutput.Controls.Add(txtOutput);
            grpOutput.Location = new Point(20, 370);
            grpOutput.Name = "grpOutput";
            grpOutput.Size = new Size(760, 160);
            grpOutput.TabIndex = 4;
            grpOutput.TabStop = false;
            grpOutput.Text = "Output (Hex for Encrypt / Plaintext for Decrypt)";
            // 
            // txtOutput
            // 
            txtOutput.BackColor = Color.WhiteSmoke;
            txtOutput.Location = new Point(10, 26);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.ScrollBars = ScrollBars.Vertical;
            txtOutput.Size = new Size(740, 120);
            txtOutput.TabIndex = 0;
            // 
            // radioEncrypt
            // 
            radioEncrypt.AutoSize = true;
            radioEncrypt.Checked = true;
            radioEncrypt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            radioEncrypt.Location = new Point(40, 25);
            radioEncrypt.Name = "radioEncrypt";
            radioEncrypt.Size = new Size(96, 24);
            radioEncrypt.TabIndex = 5;
            radioEncrypt.TabStop = true;
            radioEncrypt.Text = "ENCRYPT";
            radioEncrypt.UseVisualStyleBackColor = true;
            // 
            // radioDecrypt
            // 
            radioDecrypt.AutoSize = true;
            radioDecrypt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            radioDecrypt.Location = new Point(140, 25);
            radioDecrypt.Name = "radioDecrypt";
            radioDecrypt.Size = new Size(95, 24);
            radioDecrypt.TabIndex = 6;
            radioDecrypt.Text = "DECRYPT";
            radioDecrypt.UseVisualStyleBackColor = true;
            // 
            // grpAction
            // 
            grpAction.Controls.Add(radioDecrypt);
            grpAction.Controls.Add(radioEncrypt);
            grpAction.Controls.Add(btnAction);
            grpAction.Location = new Point(20, 300);
            grpAction.Name = "grpAction";
            grpAction.Size = new Size(760, 70);
            grpAction.TabIndex = 7;
            grpAction.TabStop = false;
            grpAction.Text = "Action";
            // 
            // DES
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 550);
            Controls.Add(grpAction);
            Controls.Add(grpOutput);
            Controls.Add(grpInput);
            Controls.Add(grpConfig);
            Controls.Add(lblTitle);
            Name = "DES";
            StartPosition = FormStartPosition.CenterParent;
            Text = "DES Implementation";
            grpConfig.ResumeLayout(false);
            grpConfig.PerformLayout();
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            grpOutput.ResumeLayout(false);
            grpOutput.PerformLayout();
            grpAction.ResumeLayout(false);
            grpAction.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpConfig;
        private System.Windows.Forms.TextBox txtKey;
        private System.Windows.Forms.Label lblKey;
        private System.Windows.Forms.RadioButton radioCBC;
        private System.Windows.Forms.RadioButton radioECB;
        private System.Windows.Forms.TextBox txtIV;
        private System.Windows.Forms.Label lblIV;
        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Button btnAction;
        private System.Windows.Forms.GroupBox grpOutput;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.RadioButton radioEncrypt;
        private System.Windows.Forms.RadioButton radioDecrypt;
        private System.Windows.Forms.GroupBox grpAction;
    }
}