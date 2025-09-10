using System;
using System.Windows.Forms;

namespace VisorImagenes
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1()); // <-- que coincida con la clase del diseñador
        }
    }
}
