namespace Lab06_Encryption.Bai03
{
    partial class Vigenere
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
            lblInput = new Label();
            txtInput = new TextBox();
            btnLoad = new Button();
            btnSolve = new Button();
            lblOutput = new Label();
            txtOutput = new TextBox();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Purple;
            lblTitle.Location = new Point(20, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(217, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Vigenère Analysis";
            // 
            // lblInput
            // 
            lblInput.AutoSize = true;
            lblInput.Location = new Point(20, 50);
            lblInput.Name = "lblInput";
            lblInput.Size = new Size(118, 20);
            lblInput.TabIndex = 1;
            lblInput.Text = "Ciphertext Input:";
            // 
            // txtInput
            // 
            txtInput.Location = new Point(20, 75);
            txtInput.Multiline = true;
            txtInput.Name = "txtInput";
            txtInput.ScrollBars = ScrollBars.Vertical;
            txtInput.Size = new Size(760, 150);
            txtInput.TabIndex = 2;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(630, 35);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(150, 35);
            btnLoad.TabIndex = 3;
            btnLoad.Text = "Load File";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnSolve
            // 
            btnSolve.BackColor = Color.Plum;
            btnSolve.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSolve.Location = new Point(20, 240);
            btnSolve.Name = "btnSolve";
            btnSolve.Size = new Size(250, 45);
            btnSolve.TabIndex = 4;
            btnSolve.Text = "Auto Solve (Kasiski/IC)";
            btnSolve.UseVisualStyleBackColor = false;
            btnSolve.Click += btnSolve_Click;
            // 
            // lblOutput
            // 
            lblOutput.AutoSize = true;
            lblOutput.Location = new Point(20, 300);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(140, 20);
            lblOutput.TabIndex = 5;
            lblOutput.Text = "Result (Key + Plain):";
            // 
            // txtOutput
            // 
            txtOutput.BackColor = Color.WhiteSmoke;
            txtOutput.Location = new Point(20, 325);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.ScrollBars = ScrollBars.Vertical;
            txtOutput.Size = new Size(760, 200);
            txtOutput.TabIndex = 6;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblStatus.ForeColor = Color.DarkMagenta;
            lblStatus.Location = new Point(280, 255);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 20);
            lblStatus.TabIndex = 7;
            // 
            // Vigenere
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 550);
            Controls.Add(lblStatus);
            Controls.Add(txtOutput);
            Controls.Add(lblOutput);
            Controls.Add(btnSolve);
            Controls.Add(btnLoad);
            Controls.Add(txtInput);
            Controls.Add(lblInput);
            Controls.Add(lblTitle);
            Name = "Vigenere";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Vigenère Cipher Analysis";
            Load += Vigenere_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblInput;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnSolve;
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.Label lblStatus;
    }
}