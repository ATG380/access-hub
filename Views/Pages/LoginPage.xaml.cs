using System.Windows.Controls;
using AccssesHab.ViewModel;

namespace AccssesHab.Views.Pages;

public partial class LoginPage : Page
{
    public LoginPage()
    {
        InitializeComponent();
        DataContext = new LoginPageModelView();
    }
}