namespace BankingApplication
{
    partial class FormMain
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
            comboBoxAccount = new ComboBox();
            btnAddAccount = new Button();
            btnShowInfo = new Button();
            btnShowTransaction = new Button();
            btnMakeTransaction = new Button();
            btnBack = new Button();
            label1 = new Label();
            label2 = new Label();
            dataGridViewInfo = new DataGridView();
            btnShowAnalytics = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInfo).BeginInit();
            SuspendLayout();
            // 
            // comboBoxAccount
            // 
            comboBoxAccount.FormattingEnabled = true;
            comboBoxAccount.Location = new Point(23, 33);
            comboBoxAccount.Name = "comboBoxAccount";
            comboBoxAccount.Size = new Size(235, 28);
            comboBoxAccount.TabIndex = 0;
            // 
            // btnAddAccount
            // 
            btnAddAccount.Location = new Point(286, 32);
            btnAddAccount.Name = "btnAddAccount";
            btnAddAccount.Size = new Size(153, 29);
            btnAddAccount.TabIndex = 1;
            btnAddAccount.Text = "Додати рахунок";
            btnAddAccount.UseVisualStyleBackColor = true;
            btnAddAccount.Click += btnAddAccount_Click;
            // 
            // btnShowInfo
            // 
            btnShowInfo.Location = new Point(460, 32);
            btnShowInfo.Name = "btnShowInfo";
            btnShowInfo.Size = new Size(174, 29);
            btnShowInfo.TabIndex = 2;
            btnShowInfo.Text = "Показати інформацію";
            btnShowInfo.UseVisualStyleBackColor = true;
            btnShowInfo.Click += btnShowInfo_Click;
            // 
            // btnShowTransaction
            // 
            btnShowTransaction.Location = new Point(640, 32);
            btnShowTransaction.Name = "btnShowTransaction";
            btnShowTransaction.Size = new Size(175, 29);
            btnShowTransaction.TabIndex = 3;
            btnShowTransaction.Text = "Показати трансакції";
            btnShowTransaction.UseVisualStyleBackColor = true;
            btnShowTransaction.Click += btnShowTransaction_Click;
            // 
            // btnMakeTransaction
            // 
            btnMakeTransaction.Location = new Point(821, 33);
            btnMakeTransaction.Name = "btnMakeTransaction";
            btnMakeTransaction.Size = new Size(153, 29);
            btnMakeTransaction.TabIndex = 4;
            btnMakeTransaction.Text = "Зробити трансакції";
            btnMakeTransaction.UseVisualStyleBackColor = true;
            btnMakeTransaction.Click += btnMakeTransaction_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(1063, 462);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(153, 29);
            btnBack.TabIndex = 5;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 10);
            label1.Name = "label1";
            label1.Size = new Size(98, 20);
            label1.TabIndex = 6;
            label1.Text = "Мої рахунки:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(23, 76);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 7;
            label2.Text = "label2";
            // 
            // dataGridViewInfo
            // 
            dataGridViewInfo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInfo.Location = new Point(12, 99);
            dataGridViewInfo.Name = "dataGridViewInfo";
            dataGridViewInfo.RowHeadersWidth = 51;
            dataGridViewInfo.Size = new Size(1227, 339);
            dataGridViewInfo.TabIndex = 8;
            // 
            // btnShowAnalytics
            // 
            btnShowAnalytics.Location = new Point(1005, 32);
            btnShowAnalytics.Name = "btnShowAnalytics";
            btnShowAnalytics.Size = new Size(185, 29);
            btnShowAnalytics.TabIndex = 9;
            btnShowAnalytics.Text = "Показати аналіеику";
            btnShowAnalytics.UseVisualStyleBackColor = true;
            btnShowAnalytics.Click += btnShowAnalytics_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1251, 503);
            Controls.Add(btnShowAnalytics);
            Controls.Add(dataGridViewInfo);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnBack);
            Controls.Add(btnMakeTransaction);
            Controls.Add(btnShowTransaction);
            Controls.Add(btnShowInfo);
            Controls.Add(btnAddAccount);
            Controls.Add(comboBoxAccount);
            Name = "FormMain";
            Text = "FormMain";
            ((System.ComponentModel.ISupportInitialize)dataGridViewInfo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxAccount;
        private Button btnAddAccount;
        private Button btnShowInfo;
        private Button btnShowTransaction;
        private Button btnMakeTransaction;
        private Button btnBack;
        private Label label1;
        private Label label2;
        private DataGridView dataGridViewInfo;
        private Button btnShowAnalytics;
    }
}