using System;
using System.Windows.Forms;

namespace TimeProga
{
    public partial class OBJECTIVE3 : Form
    {
        public OBJECTIVE3()
        {
            InitializeComponent();
        }

        public OBJECTIVE3(DateTime selectedDate) : this()
        {
        }

        private void btnShowHours_Click(object sender, EventArgs e)
        {
            txtSchedule.Clear();
            DateTime startTime = new DateTime(2026, 7, 5, 8, 30, 0);
            string result = "";

            for (int i = 1; i <= 7; i++)
            {
                result += $"{i} урок - о {startTime.ToString("HH:mm")}\r\n";

                startTime = startTime.AddMinutes(45);

                if (i == 4)
                {
                    startTime = startTime.AddMinutes(40);
                }
                else if (i < 7)
                {
                    startTime = startTime.AddMinutes(15);
                }
            }

            txtSchedule.Text = result;
        }
    }
}
