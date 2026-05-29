using System.Collections.ObjectModel;
using e_commerce.Model;
using e_commerce.Services;

namespace e_commerce.ViewModels
{
    public class OrderListViewModel
    {
        public ObservableCollection<OrderList> Orders { get; } = OrderStore.Orders;
    }
}
