using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;

namespace e_commerce.ViewModels
{
    public partial class MainPageViewModel : ObservableObject
    {
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsProductSelected))]
        [NotifyPropertyChangedFor(nameof(IsOrderListSelected))]
        [NotifyPropertyChangedFor(nameof(IsCollectionSelected))]
        [NotifyPropertyChangedFor(nameof(IsCartSelected))]
        private string selectedTab = "Product";

        public MainPageViewModel()
        {
            ShowProductCommand = new Command(() => SelectedTab = "Product");
            ShowOrderListCommand = new Command(() => SelectedTab = "OrderList");
            ShowCollectionCommand = new Command(() => SelectedTab = "Collections");
            ShowCartCommand = new Command(() => SelectedTab = "Cart");
        }

        public ICommand ShowProductCommand { get; }

        public ICommand ShowOrderListCommand { get; }

        public ICommand ShowCollectionCommand { get; }

        public ICommand ShowCartCommand { get; }

        public bool IsProductSelected => SelectedTab == "Product";

        public bool IsOrderListSelected => SelectedTab == "OrderList";

        public bool IsCollectionSelected => SelectedTab == "Collections";

        public bool IsCartSelected => SelectedTab == "Cart";
    }
}
