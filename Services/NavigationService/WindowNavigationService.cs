using System.Windows;
using System.Windows.Controls;

namespace AccssesHab.Services;

public class WindowNavigationService : INavigationService
{
    private Window m_Window;
    public WindowNavigationService(MainWindow mainWindow)
    {
        m_Window = mainWindow;
    }

    public void NavigateTo<TPage>() where TPage : Page
    {
        var page = Activator.CreateInstance<TPage>(); 
        m_Window.Content = page;
    }
}