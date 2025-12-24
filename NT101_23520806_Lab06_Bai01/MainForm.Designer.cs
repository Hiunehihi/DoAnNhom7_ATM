namespace Lab06_Encryption
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            btnTask3 = new Button();
            btnTask4 = new Button();
            btnTask5 = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(170, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(208, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ENCRYPTION";
            lblTitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnTask3
            // 
            btnTask3.BackColor = Color.White;
            btnTask3.Font = new Font("Segoe UI", 11F);
            btnTask3.Location = new Point(100, 98);
            btnTask3.Name = "btnTask3";
            btnTask3.Size = new Size(340, 50);
            btnTask3.TabIndex = 3;
            btnTask3.Text = "Vigenère (Auto Solve)";
            btnTask3.UseVisualStyleBackColor = false;
            btnTask3.Click += btnTask3_Click;
            // 
            // btnTask4
            // 
            btnTask4.BackColor = Color.White;
            btnTask4.Font = new Font("Segoe UI", 11F);
            btnTask4.Location = new Point(100, 181);
            btnTask4.Name = "btnTask4";
            btnTask4.Size = new Size(340, 50);
            btnTask4.TabIndex = 4;
            btnTask4.Text = "DES Implementation";
            btnTask4.UseVisualStyleBackColor = false;
            btnTask4.Click += btnTask4_Click;
            // 
            // btnTask5
            // 
            btnTask5.BackColor = Color.White;
            btnTask5.Font = new Font("Segoe UI", 11F);
            btnTask5.Location = new Point(100, 273);
            btnTask5.Name = "btnTask5";
            btnTask5.Size = new Size(340, 50);
            btnTask5.TabIndex = 5;
            btnTask5.Text = "AES Implementation";
            btnTask5.UseVisualStyleBackColor = false;
            btnTask5.Click += btnTask5_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(540, 450);
            Controls.Add(btnTask5);
            Controls.Add(btnTask4);
            Controls.Add(btnTask3);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Review Encryption Algorithms";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnTask3;
        private System.Windows.Forms.Button btnTask4;
        private System.Windows.Forms.Button btnTask5;
    }
}