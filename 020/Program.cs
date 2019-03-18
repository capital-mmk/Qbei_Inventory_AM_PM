using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace _20ダイアテック_高難易度_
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
                Application.Run(new frm020());
            else
                Application.Run(new frm020(args[0]));
        }
    }
}
