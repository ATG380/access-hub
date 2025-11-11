using System.Windows;
using System.Windows.Controls;
using AccssesHab.Commnads;
using AccssesHab.Models;
using AccssesHab.Services;
using AccssesHab.Services.EncryptedService;
using AccssesHab.Views.Pages;
using Microsoft.Extensions.DependencyInjection;

namespace AccssesHab.ViewModel;

public class SingUpPageViewModel: ViewModelBase
{

    public string Name
    {
        get => m_Name;
        set
        {
            m_Name = value;
            OnPropertyChanged();
        }
    }
    public string Login
    {
        get => m_Login;
        set
        {
            m_Login = value;
            OnPropertyChanged();
        }
    }
    
    private string m_Name;
    private string m_Login;
    private string m_Password;
    
    
    
    public RelayCommand SignUpCommand { get; }
    public RelayCommand BackCommand { get; }
    public RelayCommand PasswordChangedCommand { get; }
    
    private readonly INavigationService m_NavigationService;
    private readonly IUserService m_UserService;
    private readonly IPasswordHasher m_PasswordHasher;

    public SingUpPageViewModel()
    {
        m_NavigationService = App.ServiceProvider.GetService<INavigationService>()!;
        m_UserService = App.ServiceProvider.GetService<IUserService>()!;
        m_PasswordHasher = App.ServiceProvider.GetService<IPasswordHasher>()!;
        
        BackCommand = new RelayCommand(_ => Back());
        SignUpCommand = new RelayCommand(_ => SignUp(), _ => IsCanSingUp());
        PasswordChangedCommand = new RelayCommand(o =>
        {
            var pswBox = o as PasswordBox;
            if (pswBox != null && !string.IsNullOrWhiteSpace(pswBox.Password))
            {
                m_Password = pswBox.Password;
            }
            else m_Password = String.Empty;
            
            Console.WriteLine($"Name:{Name} Login:{Login} m_Password:{m_Password}" );

        });
    }
    
    private void SignUp()
    {
        if(!m_UserService.SingUpUser(m_Name, m_Login, m_PasswordHasher.HashPassword(m_Password)))
        {
            MessageBox.Show("ConstainsUser");
            return;
        }

        if (!m_UserService.LoginUser(m_Login, m_Password, out var user))
        {
            MessageBox.Show("error login");
            return;
        }

        Console.WriteLine(user.ToDebugString());
        m_NavigationService.NavigateTo<UserPage>();
    }

    public bool IsCanSingUp() => !string.IsNullOrWhiteSpace(m_Name) && !string.IsNullOrWhiteSpace(m_Login) && !string.IsNullOrWhiteSpace(m_Password);

    private void Back()
    {
        m_NavigationService.NavigateTo<LoginPage>();
    }
}