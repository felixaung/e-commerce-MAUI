using CommunityToolkit.Maui.Extensions;
using e_commerce.ViewModels;
using e_commerce.Views.Popup;

namespace e_commerce.Views;

public partial class CartItems : ContentView
{
    private readonly CartItemViewModel viewModel = new();

    public CartItems()
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
    
    private async void Order_Clicked(object sender, EventArgs e)
    {

        var currentPage = Window?.Page ?? Application.Current?.Windows.FirstOrDefault()?.Page;

        if (viewModel.CartItems.Count == 0)
        {
            if (currentPage is not null)
            {
                await currentPage.DisplayAlert("Empty Cart", "Please add items to your cart before ordering.", "OK");
            }
            return;
        }


        if (currentPage is not null)
        {
            await currentPage.ShowPopupAsync(
                new OrderConfirmPopup(viewModel.TotalQty, viewModel.TotalPrice));
        }
    }
}
