using e_commerce.ViewModels;

namespace e_commerce.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            ProductListView.ProductSelected += ProductListView_ProductSelected;
            ProductDetailView.BackRequested += ProductDetailView_BackRequested;

            if (BindingContext is MainPageViewModel viewModel)
            {
                viewModel.PropertyChanged += (_, _) =>
                {
                    if (!viewModel.IsProductSelected)
                    {
                        ShowProductList();
                    }
                };
            }
        }

        private async void ProductListView_ProductSelected(object? sender, int productId)
        {
            await ProductDetailView.LoadProductDetailAsync(productId);
            ProductListContainer.IsVisible = false;
            ProductDetailContainer.IsVisible = true;
        }

        private void ProductDetailView_BackRequested(object? sender, EventArgs e)
        {
            ShowProductList();
        }

        private void ShowProductList()
        {
            ProductDetailContainer.IsVisible = false;
            ProductListContainer.IsVisible = true;
        }
    }
}
