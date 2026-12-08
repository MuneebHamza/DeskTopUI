using ToyShopApplication;

namespace ToyShopApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            try
            {
                AppData.Init();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not connect to the database: " + ex.Message, "Error");
                return;
            }
            Application.Run(new WelcomeForm());
        }
    }
}