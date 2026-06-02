using POS.BLL;
using POS.Models;

namespace POS
{
    internal static class Program
    {
        public static AuthorizedUser AuthorizedUser { get; set; }
        public static ServiceContainer Services { get; } = new ServiceContainer(new DAL.POSDbContext());
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmVendors());
        }
    }
}