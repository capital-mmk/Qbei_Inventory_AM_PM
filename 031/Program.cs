using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace _031アキボウ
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
                Application.Run(new frm031());
            else
                Application.Run(new frm031(args[0]));
        }
    }
}
