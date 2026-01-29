using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Pos.App.Services;
using Pos.App.Views;

namespace Pos.App.ViewModels;

public partial class ShellViewModel : ObservableObject
{
    private readonly IServiceProvider _sp;

    public NavigationService NavService { get; }

    [ObservableProperty]
    private string currentUser = "Hüseyin";

    [ObservableProperty]
    private string searchText = "";

    public ShellViewModel(NavigationService navService, IServiceProvider sp)
    {
        NavService = navService;
        _sp = sp;
    }

    [RelayCommand]
    private void GoSale()
    {
        NavService.CurrentView = _sp.GetRequiredService<SaleView>();
        NavService.LeftPanel = _sp.GetRequiredService<CartPanelView>();
        NavService.RightPanel = _sp.GetRequiredService<CategoriesPanelView>();
    }

    [RelayCommand]
    private void GoOpenOrders()
    {
        NavService.CurrentView = _sp.GetRequiredService<OpenOrdersView>();
        NavService.LeftPanel = _sp.GetRequiredService<CartPanelView>();       // istersen ayrı panel yaparsın
        NavService.RightPanel = _sp.GetRequiredService<CategoriesPanelView>(); // istersen boş panel yaparsın
    }
}
