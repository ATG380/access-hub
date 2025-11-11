using System.Windows.Controls;

namespace AccssesHab.Services;

public interface INavigationService
{
    void NavigateTo<TPage>() where TPage : Page;
}