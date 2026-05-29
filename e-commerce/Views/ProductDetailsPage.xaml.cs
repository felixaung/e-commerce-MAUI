using e_commerce.ViewModels;
using e_commerce.Model;
using e_commerce.Services;

namespace e_commerce.Views
{
    public partial class ProductDetailsPage : ContentView
    {
        private readonly ProductDetailViewModel viewModel = new();
        private ProductDetail? currentProductDetail;
        private Border? selectedSizeBorder;
        public event EventHandler? BackRequested;

        public ProductDetailsPage()
        {
            InitializeComponent();
            BindingContext = viewModel;
            DetailContent.IsVisible = false;
        }

        public async Task LoadProductDetailAsync(int productId)
        {
            await viewModel.LoadProductDetailAsync();

            var productDetail = viewModel.ProductDetails.FirstOrDefault(product => product.Id == productId);

            DetailContent.IsVisible = productDetail is not null;
            NotFoundLabel.IsVisible = productDetail is null;

            if (productDetail is not null)
            {
                currentProductDetail = productDetail;
                selectedSizeBorder = null;
                CartMessageLabel.IsVisible = false;
                BindingContext = productDetail;
            }
        }

        private void GoBack(object sender, EventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void AddToCart(object sender, EventArgs e)
        {
            if (currentProductDetail is null)
            {
                return;
            }


            CartStore.Add(new CartItem
            {
                ProductId = currentProductDetail.Id,
                Name = currentProductDetail.Name,
                Price = currentProductDetail.Price,
                Qty = 1,
            });

            CartMessageLabel.Text = $"Added {currentProductDetail.Name}";
            CartMessageLabel.IsVisible = true;




        }


    }
}
