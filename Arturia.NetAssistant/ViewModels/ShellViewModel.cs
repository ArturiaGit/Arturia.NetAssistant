using Prism.Commands;
using Prism.Mvvm;
using Prism.Navigation.Regions;

namespace Arturia.NetAssistant.ViewModels;

public sealed class ShellViewModel : BindableBase
{
    public const string ContentRegionName = "ContentRegion";

    private readonly IRegionManager _regionManager;

    public ShellViewModel(IRegionManager regionManager)
    {
        _regionManager = regionManager;
        NavigateCommand = new DelegateCommand<string>(Navigate);
    }

    public DelegateCommand<string> NavigateCommand { get; }

    private void Navigate(string? viewName)
    {
        if (!string.IsNullOrWhiteSpace(viewName))
        {
            _regionManager.RequestNavigate(ContentRegionName, viewName);
        }
    }
}
