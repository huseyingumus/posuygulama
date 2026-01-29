using Pos.App.ViewModels;
using System.Windows.Controls;

namespace Pos.App.Views
{
    public partial class CartPanelView : UserControl
    {
        public CartPanelView(SaleViewModel vm)
        {
            InitializeComponent();
            DataContext = vm; // cart, sale ile aynı VM
        }
    }
}
