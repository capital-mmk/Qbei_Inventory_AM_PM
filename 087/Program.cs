using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace _87ダートフリーク
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string [] args)
        {
            args = new string[] {"0"};
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (args.Count() == 0)
                Application.Run(new frm087());
            else
                Application.Run(new frm087(args[0]));
        }
    }
}
