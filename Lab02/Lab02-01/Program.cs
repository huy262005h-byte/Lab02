using System;
using System.Windows.Forms;

namespace Lab02_01
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmMayTinh());
        }
    }
}
