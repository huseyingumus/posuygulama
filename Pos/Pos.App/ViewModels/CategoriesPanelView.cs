using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace Pos.App.ViewModels;

public partial class CategoriesPanelViewModel : ObservableObject
{
    public ObservableCollection<string> Categories { get; } =
    [
        "Hamburger",
        "Pizza",
        "İçecek",
        "Tatlı"
    ];
}
