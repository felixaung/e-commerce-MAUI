using System.Collections.ObjectModel;
using e_commerce.Model;

namespace e_commerce.Services
{
    public static class CartStore
    {
        public static ObservableCollection<CartItem> Items { get; } = new();

        public static void Add(CartItem item)
        {
            Items.Add(item);
        }

        public static void Clear()
        {
            Items.Clear();
        }
    }
}
