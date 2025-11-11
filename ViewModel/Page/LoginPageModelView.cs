using System.Resources;
using System.Windows.Controls;
using AccssesHab.Commnads;
using AccssesHab.Services;
using AccssesHab.Services.EncryptedService;
using AccssesHab.Views.Pages;
using Microsoft.Extensions.DependencyInjection;

namespace AccssesHab.ViewModel;

public class LoginPageModelView: ViewModelBase
{
    public string Login
    {
        get => m_Login;
        set
        {
            m_Login = value;
            OnPropertyChanged();
        }
    }  
    public string ErrorMessage
    {
        get => m_ErrorMessage;
        set
        {
            m_ErrorMessage = value;
            OnPropertyChanged();
        }
    } 
    public string Password
    {
        get => m_Password;
        set
        {
            m_Password = value;
            OnPropertyChanged();
        }
    }

    public RelayCommand SingUpCommand { get; }
    public RelayCommand TryLoginCommand { get; }
    public RelayCommand PasswordChangedCommand { get; }
    
    private string m_Login;
    private string m_Password;
    private string m_ErrorMessage;
    private readonly IPasswordHasher m_PasswordHasher;
    private readonly INavigationService m_NavigationService;
    private readonly IUserService m_UserService;

    public LoginPageModelView()
    {
        m_UserService = App.ServiceProvider.GetService<IUserService>()!;
        m_NavigationService = App.ServiceProvider.GetService<INavigationService>()!;
        m_PasswordHasher = App.ServiceProvider.GetService<IPasswordHasher>()!;
     
        SingUpCommand = new RelayCommand(_ => SingUp());
        TryLoginCommand = new RelayCommand(_ => TryLogin(),_ => IsCanLogin());
        PasswordChangedCommand = new RelayCommand(o =>
        {
            var pswBox = o as PasswordBox;
            if (pswBox != null && !string.IsNullOrWhiteSpace(pswBox.Password))
            {
                m_Password = pswBox.Password;
            }
            else m_Password = String.Empty;
        });
    }

    private void SingUp()
    {
        m_NavigationService.NavigateTo<SingUpPage>();
    }

    private void TryLogin()
    {
        if(!m_UserService.LoginUser(m_Login, m_Password, out var user))
        {
            ErrorMessage = "Wrong login or password"; 
            return;
        }
        ErrorMessage = string.Empty;  
        m_NavigationService.NavigateTo<UserPage>();
    }
    
    private bool IsCanLogin() => !string.IsNullOrWhiteSpace(m_Login) && !string.IsNullOrWhiteSpace(m_Password);
}