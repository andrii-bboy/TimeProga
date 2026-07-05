using System;
using System.Windows.Forms;

namespace TimeProga
{
    public partial class OBJECTIVE1 : Form
    {
        public OBJECTIVE1()
        {
            InitializeComponent();
        }

        private void btnTimeNow_Click(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;

            string timeString = now.ToString("dddd, dd MMMM yyyy Року, HH:mm:ss", new System.Globalization.CultureInfo("uk-UA"));

            MessageBox.Show(timeString, "Поточний час", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnNextForm_Click(object sender, EventArgs e)
        {
            OBJECTIVE2 form2 = new OBJECTIVE2();
            form2.Show();
        }
    }
}
