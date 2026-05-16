using System;
using System.Windows.Forms;

namespace SumarElementosListbox
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // ✅ Ahora arranca con el Login (Form2) en lugar de Form1
            Application.Run(new Form2());
        }
    }
}