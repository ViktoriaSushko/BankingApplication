namespace BankingApplication
{
    partial class FormMakeTransaction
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
            dateTimePicker_TR = new DateTimePicker();
            comboBoxType_TR = new ComboBox();
            comboBoxName_TR = new ComboBox();
            txtBoxDescriptionOf_TR = new TextBox();
            numUpDownAmountOf_TR = new NumericUpDown();
            btnOkTransaction = new Button();
            btnTransactionCancel = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)numUpDownAmountOf_TR).BeginInit();
            SuspendLayout();
            // 
            // dateTimePicker_TR
            // 
            dateTimePicker_TR.Location = new Point(24, 27);
            dateTimePicker_TR.Name = "dateTimePicker_TR";
            dateTimePicker_TR.Size = new Size(250, 27);
            dateTimePicker_TR.TabIndex = 0;
            // 
            // comboBoxType_TR
            // 
            comboBoxType_TR.FormattingEnabled = true;
            comboBoxType_TR.Location = new Point(24, 86);
            comboBoxType_TR.Name = "comboBoxType_TR";
            comboBoxType_TR.Size = new Size(250, 28);
            comboBoxType_TR.TabIndex = 1;
            // 
            // comboBoxName_TR
            // 
            comboBoxName_TR.FormattingEnabled = true;
            comboBoxName_TR.Location = new Point(24, 148);
            comboBoxName_TR.Name = "comboBoxName_TR";
            comboBoxName_TR.Size = new Size(250, 28);
            comboBoxName_TR.TabIndex = 2;
            // 
            // txtBoxDescriptionOf_TR
            // 
            txtBoxDescriptionOf_TR.Location = new Point(24, 202);
            txtBoxDescriptionOf_TR.Multiline = true;
            txtBoxDescriptionOf_TR.Name = "txtBoxDescriptionOf_TR";
            txtBoxDescriptionOf_TR.Size = new Size(250, 100);
            txtBoxDescriptionOf_TR.TabIndex = 3;
            // 
            // numUpDownAmountOf_TR
            // 
            numUpDownAmountOf_TR.Location = new Point(24, 340);
            numUpDownAmountOf_TR.Name = "numUpDownAmountOf_TR";
            numUpDownAmountOf_TR.Size = new Size(250, 27);
            numUpDownAmountOf_TR.TabIndex = 4;
            // 
            // btnOkTransaction
            // 
            btnOkTransaction.Location = new Point(36, 392);
            btnOkTransaction.Name = "btnOkTransaction";
            btnOkTransaction.Size = new Size(94, 29);
            btnOkTransaction.TabIndex = 5;
            btnOkTransaction.Text = "Ok";
            btnOkTransaction.UseVisualStyleBackColor = true;
            btnOkTransaction.Click += btnOkTransaction_Click;
            // 
            // btnTransactionCancel
            // 
            btnTransactionCancel.Location = new Point(168, 392);
            btnTransactionCancel.Name = "btnTransactionCancel";
            btnTransactionCancel.Size = new Size(94, 29);
            btnTransactionCancel.TabIndex = 6;
            btnTransactionCancel.Text = "Cancel";
            btnTransactionCancel.UseVisualStyleBackColor = true;
            btnTransactionCancel.Click += btnTransactionCancel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 4);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 7;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 63);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 8;
            label2.Text = "label2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(24, 125);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 9;
            label3.Text = "label3";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(24, 179);
            label4.Name = "label4";
            label4.Size = new Size(50, 20);
            label4.TabIndex = 10;
            label4.Text = "label4";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(24, 317);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 11;
            label5.Text = "label5";
            // 
            // FormMakeTransaction
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(451, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnTransactionCancel);
            Controls.Add(btnOkTransaction);
            Controls.Add(numUpDownAmountOf_TR);
            Controls.Add(txtBoxDescriptionOf_TR);
            Controls.Add(comboBoxName_TR);
            Controls.Add(comboBoxType_TR);
            Controls.Add(dateTimePicker_TR);
            Name = "FormMakeTransaction";
            Text = "FormMakeTransaction";
            ((System.ComponentModel.ISupportInitialize)numUpDownAmountOf_TR).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dateTimePicker_TR;
        private ComboBox comboBoxType_TR;
        private ComboBox comboBoxName_TR;
        private TextBox txtBoxDescriptionOf_TR;
        private NumericUpDown numUpDownAmountOf_TR;
        private Button btnOkTransaction;
        private Button btnTransactionCancel;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}