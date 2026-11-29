namespace Tyuiu.FedorovskikhEO.Sprint7.Project.V12
{
    internal static class Program_FEO
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormCatalog_FEO());
        }
    }
}
