using AccssesHab.Services;
using AccssesHab.Views.Pages;
using Microsoft.Extensions.DependencyInjection;

namespace AccssesHab.ViewModel;

public class MainWindowViewModel: ViewModelBase
{
    private INavigationService m_NavigationService;
   
    public void Initialize()
    {
        m_NavigationService = App.ServiceProvider.GetService<INavigationService>()!;
        m_NavigationService.NavigateTo<LoginPage>();
    }
}