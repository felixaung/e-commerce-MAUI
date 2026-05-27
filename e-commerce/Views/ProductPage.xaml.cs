using e_commerce.ViewModels;
using e_commerce.Model;

namespace e_commerce.Views;

public partial class ProductPage : ContentView
{

    private readonly ProductViewModel _productViewModel = new();
    private bool _loaded;

    public event EventHandler<int>? ProductSelected;

    public ProductPage()
	{

        InitializeComponent();
        BindingContext = _productViewModel;
        Loaded += ProductPage_Loaded;

    }

    private async void ProductPage_Loaded(object? sender, EventArgs e)
    {
        if (_loaded) return;

        _loaded = true;
        await _productViewModel.LoadProductsAsync();
    }

    private void ProductsCollection_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Product product)
        {
            return;
        }

        ProductsCollection.SelectedItem = null;
        ProductSelected?.Invoke(this, product.Id);
    }
}
