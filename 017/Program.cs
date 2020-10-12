using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace _17インターマックス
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
                Application.Run(new frm017());
            else
                Application.Run(new frm017(args[0]));
        }
    }
}
