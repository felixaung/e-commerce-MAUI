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
        private string? selectedSize;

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
                selectedSize = null;
                selectedSizeBorder = null;
                CartMessageLabel.IsVisible = false;
                BindingContext = productDetail;
            }
        }

        private void GoBack(object sender, EventArgs e)
        {
            ClearSelectedSize();
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void SizeTapped(object sender, TappedEventArgs e)
        {
            if (sender is not Border border || border.BindingContext is not string size)
            {
                return;
            }

            if (selectedSize == size)
            {
                SetSizeSelected(border, false);
                selectedSize = null;
                selectedSizeBorder = null;
                return;
            }

            if (selectedSizeBorder is not null)
            {
                SetSizeSelected(selectedSizeBorder, false);
            }

            selectedSize = size;
            selectedSizeBorder = border;
            SetSizeSelected(border, true);
        }

        private void AddToCart(object sender, EventArgs e)
        {
            if (currentProductDetail is null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(selectedSize))
            {
                CartMessageLabel.Text = "Select a size first.";
                CartMessageLabel.IsVisible = true;
                return;
            }

            CartStore.Add(new CartItem
            {
                ProductId = currentProductDetail.Id,
                Name = currentProductDetail.Name,
                Size = selectedSize,
                Price = currentProductDetail.Price
            });

            CartMessageLabel.Text = $"Added {currentProductDetail.Name} / {selectedSize} to cart.";
            CartMessageLabel.IsVisible = true;
            ClearSelectedSize();

        }

        private static void SetSizeSelected(Border border, bool isSelected)
        {
            border.BackgroundColor = isSelected ? Colors.DarkGreen : Colors.Transparent;

            if (border.Content is Label label)
            {
                label.TextColor = isSelected ? Colors.White : Colors.DarkGreen;
            }
        }

        private void ClearSelectedSize()
        {
            if (selectedSizeBorder is not null)
            {
                SetSizeSelected(selectedSizeBorder, false);
            }

            selectedSize = null;
            selectedSizeBorder = null;
        }
    }
}
