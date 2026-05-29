using e_commerce.ViewModels;

namespace e_commerce.Views;

public partial class OrderList : ContentView
{
    public OrderList()
    {
        InitializeComponent();
        BindingContext = new OrderListViewModel();
    }
}
