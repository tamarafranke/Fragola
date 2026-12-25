/* File Manager using Windows Forms
 * Author: Thomas Franke, Date: 2026.5.6
 */

namespace FileManager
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
            Application.Run(new FileManager());
        }
    }
}