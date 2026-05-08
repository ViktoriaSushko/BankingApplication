namespace BankingApplication
{
    partial class FormRegistration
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
            btnConfirm = new Button();
            btnCancel = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtBoxName = new TextBox();
            txtBoxEmail = new TextBox();
            txtBoxPass = new TextBox();
            txtBoxPassConfirm = new TextBox();
            txtBoxKeyCcnfirm = new TextBox();
            label5 = new Label();
            btnKeyOk = new Button();
            SuspendLayout();
            // 
            // btnConfirm
            // 
            btnConfirm.Location = new Point(32, 327);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(107, 35);
            btnConfirm.TabIndex = 4;
            btnConfirm.Text = "Підтвердити";
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(168, 327);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(107, 35);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 15);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 6;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 70);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 7;
            label2.Text = "label2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(32, 132);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 8;
            label3.Text = "label3";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(32, 188);
            label4.Name = "label4";
            label4.Size = new Size(50, 20);
            label4.TabIndex = 9;
            label4.Text = "label4";
            // 
            // txtBoxName
            // 
            txtBoxName.Location = new Point(32, 38);
            txtBoxName.Name = "txtBoxName";
            txtBoxName.Size = new Size(243, 27);
            txtBoxName.TabIndex = 10;
            // 
            // txtBoxEmail
            // 
            txtBoxEmail.Location = new Point(32, 93);
            txtBoxEmail.Name = "txtBoxEmail";
            txtBoxEmail.Size = new Size(243, 27);
            txtBoxEmail.TabIndex = 11;
            // 
            // txtBoxPass
            // 
            txtBoxPass.Location = new Point(32, 155);
            txtBoxPass.Name = "txtBoxPass";
            txtBoxPass.Size = new Size(243, 27);
            txtBoxPass.TabIndex = 12;
            // 
            // txtBoxPassConfirm
            // 
            txtBoxPassConfirm.Location = new Point(32, 211);
            txtBoxPassConfirm.Name = "txtBoxPassConfirm";
            txtBoxPassConfirm.Size = new Size(243, 27);
            txtBoxPassConfirm.TabIndex = 13;
            // 
            // txtBoxKeyCcnfirm
            // 
            txtBoxKeyCcnfirm.Location = new Point(32, 266);
            txtBoxKeyCcnfirm.Name = "txtBoxKeyCcnfirm";
            txtBoxKeyCcnfirm.Size = new Size(125, 27);
            txtBoxKeyCcnfirm.TabIndex = 14;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(32, 243);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 15;
            label5.Text = "label5";
            // 
            // btnKeyOk
            // 
            btnKeyOk.Location = new Point(181, 266);
            btnKeyOk.Name = "btnKeyOk";
            btnKeyOk.Size = new Size(94, 29);
            btnKeyOk.TabIndex = 16;
            btnKeyOk.Text = "Ok";
            btnKeyOk.UseVisualStyleBackColor = true;
            // 
            // FormRegistration
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnKeyOk);
            Controls.Add(label5);
            Controls.Add(txtBoxKeyCcnfirm);
            Controls.Add(txtBoxPassConfirm);
            Controls.Add(txtBoxPass);
            Controls.Add(txtBoxEmail);
            Controls.Add(txtBoxName);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnConfirm);
            Name = "FormRegistration";
            Text = "FormRegistration";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnConfirm;
        private Button btnCancel;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtBoxName;
        private TextBox txtBoxEmail;
        private TextBox txtBoxPass;
        private TextBox txtBoxPassConfirm;
        private TextBox txtBoxKeyCcnfirm;
        private Label label5;
        private Button btnKeyOk;
    }
}