using System;
using System.Windows.Forms;

namespace TimeProga
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new ApplicationContext(new OBJECTIVE1()));
        }
    }
}
