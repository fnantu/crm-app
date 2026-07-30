using Avalonia;
using Microsoft.Extensions.Configuration;
using CRM_uygulamas.Services;

namespace CRM.Linux;

class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        DatabaseHelper.Initialize(config.GetConnectionString("CRM")!);

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}
