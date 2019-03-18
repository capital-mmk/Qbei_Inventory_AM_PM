using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace _019深谷_フカヤ_
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string [] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (args.Count() == 0)
                Application.Run(new frm019());
            else
                Application.Run(new frm019(args[0]));
        }
    }
}
