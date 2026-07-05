using System;
using System.Windows.Forms;

namespace TimeProga
{
    public partial class OBJECTIVE2 : Form
    {
        public OBJECTIVE2()
        {
            InitializeComponent();
        }

        private void btnCalculateAge_Click(object sender, EventArgs e)
        {
            DateTime birthDate = dtpBirthDate.Value;
            DateTime today = DateTime.Today;
            DateTime now = DateTime.Now;

            if (birthDate > now)
            {
                MessageBox.Show("Дата народження не може бути в майбутньому.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int age = today.Year - birthDate.Year;
            if (today.Month < birthDate.Month || (today.Month == birthDate.Month && today.Day < birthDate.Day))
            {
                if (age > 0) age--;
            }

            int totalMonths = ((today.Year - birthDate.Year) * 12) + today.Month - birthDate.Month;
            if (today.Day < birthDate.Day && totalMonths > 0)
            {
                totalMonths--;
            }

            TimeSpan ageSpan = now - birthDate;
            double totalSeconds = Math.Truncate(ageSpan.TotalSeconds);
            if (totalSeconds < 0) totalSeconds = 0;

            string dayOfWeek = birthDate.ToString("dddd", new System.Globalization.CultureInfo("uk-UA"));

            string message = $"[Пункт B] Вам повних років: {age}\n" +
                             $"[Пункт B] Загалом прожито місяців: {totalMonths}\n" +
                             $"[Пункт C] Загалом прожито секунд: {totalSeconds:N0}\n" +
                             $"[Пункт D] День тижня для цієї дати: {dayOfWeek}";

            MessageBox.Show(message, "Результати аналізу дати", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void btnNextForm_Click_1(object sender, EventArgs e)
        {
            OBJECTIVE3 form3 = new OBJECTIVE3();
            form3.Show();
        }      
    }
}
