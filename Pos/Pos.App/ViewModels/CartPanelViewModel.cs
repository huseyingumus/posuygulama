using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace Pos.App.ViewModels;

public partial class CartPanelViewModel : ObservableObject
{
    public ObservableCollection<string> Items { get; } = new();

    [ObservableProperty]
    private decimal totalPrice;
}
