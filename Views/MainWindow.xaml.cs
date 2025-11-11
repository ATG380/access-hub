using System.Windows;
using AccssesHab.ViewModel;

namespace AccssesHab;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    
    public void Initialize()
    {
        var viewModel = new MainWindowViewModel();
        DataContext = viewModel;
        viewModel.Initialize();
    }
}