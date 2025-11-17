using System;
using System.Windows.Forms;

namespace ThiTracNghiemSimple
{
    internal static class Program
    {
        public static string CurrentUser;   // USERNAME (MAGV)
        public static string CurrentRole;   // TRUONG / COSO / GIANGVIEN / SINHVIEN
        public static string CurrentCampus; // "CS1" hoặc "CS2"

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());
        }
    }
}
