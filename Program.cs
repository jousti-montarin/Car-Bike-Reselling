using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            DatabaseSeeder.EnsureDemoUsersSeeded();
            Application.Run(new Login());
        }
    }
}
