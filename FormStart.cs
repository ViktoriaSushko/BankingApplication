namespace BankingApplication
{
    public partial class FormStart : Form
    {
        public FormStart()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //зчитуєть логін та пароль з текстових полів,відправляє запит на сервер для перевірки даних,
            //отримує відповідь від сервера про правильність даних,
            //якщо дані правильні, відкриває головну форму програми, якщо ні - виводить повідомлення про помилку

        }

        private void btnRegistration_Click(object sender, EventArgs e)
        {
            //водкриває форму реєстрації
        }
    }
}
