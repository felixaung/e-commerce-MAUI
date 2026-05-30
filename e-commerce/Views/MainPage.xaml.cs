using System.ComponentModel;
using e_commerce.ViewModels;

namespace e_commerce.Views
{
    public partial class MainPage : ContentPage
    {
        private readonly ProductPage productPage = new();
        private readonly ProductDetailsPage productDetailsPage = new();
        private readonly OrderList orderList = new();
        //private readonly Collections collections = new();
        private readonly CartItems cartItems = new();

        public MainPage()
        {
            InitializeComponent();

            productPage.ProductSelected += ProductPage_ProductSelected;
            productDetailsPage.BackRequested += ProductDetailsPage_BackRequested;

            if (BindingContext is MainPageViewModel viewModel)
            {
                viewModel.PropertyChanged += MainPageViewModel_PropertyChanged;
            }

            ShowProductPage();
        }

        private void MainPageViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (sender is not MainPageViewModel viewModel || e.PropertyName != nameof(MainPageViewModel.SelectedTab))
            {
                return;
            }

            switch (viewModel.SelectedTab)
            {
                case "Product":
                    ShowProductPage();
                    break;
                case "OrderList":
                    SetMainContent(orderList);
                    break;
                //case "Collections":
                //    SetMainContent(collections);
                //    break;
                case "Cart":
                    SetMainContent(cartItems);
                    break;
            }
        }

        private async void ProductPage_ProductSelected(object? sender, int productId)
        {
            await productDetailsPage.LoadProductDetailAsync(productId);
            SetMainContent(productDetailsPage);
        }

        private void ProductDetailsPage_BackRequested(object? sender, EventArgs e)
        {
            ShowProductPage();
        }

        private void ShowProductPage()
        {
            SetMainContent(productPage);
        }

        private void SetMainContent(View view)
        {
            MainContent.Content = view;
        }

        private void LogoutTapped(object sender, TappedEventArgs e)
        {
            Application.Current?.Quit();
        }
    }
}
