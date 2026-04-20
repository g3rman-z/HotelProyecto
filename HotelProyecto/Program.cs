using System;
using System.Windows.Forms;
using MaterialSkin;

namespace HotelProyecto
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Iniciar desde el Login
            Application.Run(new FrmLogin());
        }
    }
}