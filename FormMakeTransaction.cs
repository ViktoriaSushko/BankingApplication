using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BankingApplication
{
    public partial class FormMakeTransaction : Form
    {
        public FormMakeTransaction()
        {
            InitializeComponent();
            //надсилає запит на сервер заповнення для заповнення comboBoxType_TR та comboBoxName_TR даними  
            // Ініціалізуємо форму для здійснення транзакції, заповнюємо comboBoxType_TR з типами транзакцій (зняття, поповнення)
            //після запонюється comboBoxName_TR з іменами транзакцій, які відповідають вибраному типу транзакції

        }

        private void btnOkTransaction_Click(object sender, EventArgs e)
        {
            //перевіряємо, щоб всі поля були заповнені, якщо ні - виводимо повідомлення про помилку і не дозволяємо здійснити транзакцію
            // Зчитуємо дані з текстових полів та numUpDownAmountOf_TR (суми) і відправляємо запит на сервер,
            // перевіряємо щоб сума зняття не перевищувала баланс рахунку, якщо все вірно,
            //додаємо лог транзакції в базу даних і оновлюємо баланс рахунку,
            //отримує відповідь з сервера, якщо все вірно,
            //то виводимо повідомлення про успішну транзакцію, якщо ні - повідомлення про помилку
            // здійснюємо транзакцію і повертаємося до головної форми
        }

        private void btnTransactionCancel_Click(object sender, EventArgs e)
        {
            // Закриваємо форму без здійснення транзакції і повертаємося до головної форми
             this.Close();
        }
    }
}
