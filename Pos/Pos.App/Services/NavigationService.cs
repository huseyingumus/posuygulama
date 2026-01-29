using CommunityToolkit.Mvvm.ComponentModel;

namespace Pos.App.Services;

public partial class NavigationService : ObservableObject
{
    [ObservableProperty] private object? currentView;
    [ObservableProperty] private object? leftPanel;
    [ObservableProperty] private object? rightPanel;
}
