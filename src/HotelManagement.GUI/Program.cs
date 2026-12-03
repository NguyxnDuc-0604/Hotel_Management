using System;
using System.Windows.Forms;
using HotelManagement.GUI.Forms.Auth;

namespace HotelManagement.GUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormLogin());
        }
    }
}
