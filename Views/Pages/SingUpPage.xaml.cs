using System.Windows.Controls;
using AccssesHab.ViewModel;

namespace AccssesHab.Views.Pages;

public partial class SingUpPage : Page
{
    public SingUpPage()
    {
        InitializeComponent();
        DataContext = new SingUpPageViewModel();
    }
}