using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FiteWiseDiyet1
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Test için doğrudan Ana Menü'den başlat (veritabanı gerekmez)
            Application.Run(new Anamenü());
            // Normal kullanım için: Application.Run(new LoginForm());
        }
    }
}
