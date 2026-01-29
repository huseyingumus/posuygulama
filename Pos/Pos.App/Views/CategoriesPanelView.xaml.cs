using Pos.App.ViewModels;
using System.Windows.Controls;

namespace Pos.App.Views;

public partial class CategoriesPanelView : UserControl
{
    public CategoriesPanelView(CategoriesPanelViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
    }
}
