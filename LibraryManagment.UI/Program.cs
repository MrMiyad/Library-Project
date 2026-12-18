
﻿using LibraryManagment.UI.Book_Copies.Forms;
using LibraryManagment.UI.Books;
using LibraryManagment.UI.Global;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagment.UI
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
            Application.Run(new LoginForm());

            //clsGlobal.CurrentUser = BLL.UserService.GetUserByID(1);
            //Application.Run(new MainForm());


        }
    }
}
