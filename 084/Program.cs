using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace _84NBS_今期取り扱い商品無し保留_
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
                Application.Run(new frm084());
            else
                Application.Run(new frm084(args[0]));
        }
    }
}
