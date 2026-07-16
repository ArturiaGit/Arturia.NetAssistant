using Arturia.NetAssistant.ViewModels;
using Arturia.NetAssistant.Views;
using Arturia.NetAssistant.Services;
using Prism.DryIoc;
using Prism.Ioc;
using Prism.Navigation.Regions;
using System.Windows;

namespace Arturia.NetAssistant;

public partial class App : PrismApplication
{
    protected override Window CreateShell()
    {
        return Container.Resolve<MainWindow>();
    }

    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        containerRegistry.Register<ShellViewModel>();
        containerRegistry.RegisterSingleton<LogViewModel>();
        containerRegistry.Register<TcpClientService>();
        containerRegistry.Register<TcpClientViewModel>();
        containerRegistry.Register<TcpServerService>();
        containerRegistry.Register<TcpServerViewModel>();
        containerRegistry.Register<UdpService>();
        containerRegistry.Register<UdpViewModel>();
        containerRegistry.RegisterForNavigation<TcpClientView>();
        containerRegistry.RegisterForNavigation<TcpServerView>();
        containerRegistry.RegisterForNavigation<UdpView>();
        containerRegistry.RegisterForNavigation<LogView>();
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();
        Container.Resolve<LogViewModel>();
        Container.Resolve<IRegionManager>()
            .RequestNavigate(ShellViewModel.ContentRegionName, nameof(TcpClientView));
    }
}
