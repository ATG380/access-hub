using System.Windows;
using AccssesHab.Services;
using AccssesHab.Services.EncryptedService;
using DotNetEnv;
using Microsoft.Extensions.DependencyInjection;

namespace AccssesHab;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    public static IServiceProvider ServiceProvider { get; private set; }
    
    protected override void OnStartup(StartupEventArgs e)
    {
        Env.Load(); // Загружает .env в переменные окружения
        
        var mainWindow = new MainWindow();
        MainWindow = mainWindow;

    //<!--StartupUri="/Views/MainWindow.xaml"-->
        var services = new ServiceCollection();
        services.AddSingleton(mainWindow);
        services.AddSingleton<IPasswordHasher, PasswordHasherService>();
        services.AddSingleton<IEncryptedService, AESEncryptedService>();
        services.AddSingleton<INavigationService, WindowNavigationService>();
        services.AddSingleton<IUserService, UserDBService>();
    
        ServiceProvider = services.BuildServiceProvider();
        
        base.OnStartup(e);
        
        mainWindow.Initialize();
        MainWindow.Show();
    }
}