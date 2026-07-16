using Arturia.NetAssistant.ViewModels;
using System.Windows;

namespace Arturia.NetAssistant;

public partial class MainWindow : Window
{
    public MainWindow(ShellViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
