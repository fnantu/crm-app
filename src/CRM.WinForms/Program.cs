using CRM_uygulamas.Services;
using Microsoft.Extensions.Configuration;

namespace CRM_uygulamas
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            DatabaseHelper.Initialize(config.GetConnectionString("CRM")!);

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
