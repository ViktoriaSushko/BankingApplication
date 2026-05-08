using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BankingApplication
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void btnAddAccount_Click(object sender, EventArgs e)
        {
            // Відкриваємо форму для додавання нового рахунку
        }

        private void btnShowInfo_Click(object sender, EventArgs e)
        {
            //считує з comboBoxAccount вибраний рахунок або всі
            // доє запрс на сервер для отримання інформації про рахунки клієнта
            // отримує відповідь з сервера і відображає її в dataGridViewInfo
           
        }

        private void btnShowTransaction_Click(object sender, EventArgs e)
        {
            // Считує з comboBoxAccount вибраний рахунок або всі і доє запрс на сервер для отримання інформації
            // про транзакції клієнта і відображає її в dataGridViewInfo
        }

        private void btnMakeTransaction_Click(object sender, EventArgs e)
        {
            // Відкриваємо форму для здійснення транзакції
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            // Повертаємося до форми входу
        }

        private void btnShowAnalytics_Click(object sender, EventArgs e)
        {
            //???
        }
    }
}
