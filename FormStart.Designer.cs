namespace BankingApplication
{
    partial class FormStart
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtBoxLogin = new TextBox();
            txtBoxPass = new TextBox();
            btnLogin = new Button();
            btnRegistration = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtBoxLogin
            // 
            txtBoxLogin.Location = new Point(27, 56);
            txtBoxLogin.Name = "txtBoxLogin";
            txtBoxLogin.Size = new Size(266, 27);
            txtBoxLogin.TabIndex = 0;
            // 
            // txtBoxPass
            // 
            txtBoxPass.Location = new Point(27, 115);
            txtBoxPass.Name = "txtBoxPass";
            txtBoxPass.Size = new Size(266, 27);
            txtBoxPass.TabIndex = 1;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(105, 175);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(136, 29);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Вхід";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnRegistration
            // 
            btnRegistration.Location = new Point(105, 228);
            btnRegistration.Name = "btnRegistration";
            btnRegistration.Size = new Size(136, 29);
            btnRegistration.TabIndex = 3;
            btnRegistration.Text = "Регістрація";
            btnRegistration.UseVisualStyleBackColor = true;
            btnRegistration.Click += btnRegistration_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 33);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 4;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 92);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 5;
            label2.Text = "label2";
            // 
            // FormStart
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnRegistration);
            Controls.Add(btnLogin);
            Controls.Add(txtBoxPass);
            Controls.Add(txtBoxLogin);
            Name = "FormStart";
            Text = "Вітаю в нашому додатку";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBoxLogin;
        private TextBox txtBoxPass;
        private Button btnLogin;
        private Button btnRegistration;
        private Label label1;
        private Label label2;
    }
}
