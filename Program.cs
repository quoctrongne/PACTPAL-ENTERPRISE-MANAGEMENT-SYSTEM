namespace AppCNPM
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new AppCNPM.GUI.Account.Login());
            //Application.Run(new AppCNPM.GUI.HomePage.HomePage("NS0001"));
            //Application.Run(new AppCNPM.GUI.Employee.ChangeRoleEmployee("NS0011","4"));
        }
    }
}