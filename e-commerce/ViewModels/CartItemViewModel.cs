using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using e_commerce.Model;
using e_commerce.Services;

namespace e_commerce.ViewModels
{
    public partial class CartItemViewModel : ObservableObject
    {
        public ObservableCollection<CartItem> CartItems { get; } = CartStore.Items;

        public string CartTitle => CartItems.Count == 0 ? "My Cart" : $"My Cart ({CartItems.Count})";

        public int TotalQty => CartItems.Sum(item => item.Qty);

        public decimal TotalPrice => CartItems.Sum(item => item.Price * item.Qty);

        public CartItemViewModel()
        {
            CartItems.CollectionChanged += (_, _) =>
            {
                OnPropertyChanged(nameof(CartTitle));
                OnPropertyChanged(nameof(TotalQty));
                OnPropertyChanged(nameof(TotalPrice));
            };
        }
    }
}
