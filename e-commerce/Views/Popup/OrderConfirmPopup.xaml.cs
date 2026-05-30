using CommunityToolkit.Maui.Extensions;
using e_commerce.Services;

namespace e_commerce.Views.Popup;

public partial class OrderConfirmPopup : CommunityToolkit.Maui.Views.Popup
{
    private readonly decimal totalPrice;

    public string TotalQtyText { get; }
    public string TotalPriceText { get; }

    public OrderConfirmPopup(int totalQty, decimal totalPrice)
    {
        InitializeComponent();

        this.totalPrice = totalPrice;
        TotalQtyText = $"Total Qty: {totalQty}";
        TotalPriceText = $"Total Price: {totalPrice:C}";

        BindingContext = this;
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await CloseAsync();
    }

    private async void OnOkClicked(object sender, EventArgs e)
    {
        var currentPage = Application.Current?.Windows.FirstOrDefault()?.Page;

        if (currentPage is null)
        {
            return;
        }

        var paymentPopup = new PaymentCalculatorPopup(totalPrice);
        paymentPopup.PaymentAccepted += (_, _) =>
        {
            SaveOrder("Paid");
        };

        await CloseAsync();
        await currentPage.ShowPopupAsync(paymentPopup);
    }

    private async void OnCODClicked(object sender, EventArgs e)
    {
        SaveOrder("Not Paid");
        await CloseAsync();
    }

    private void SaveOrder(string status)
    {
        OrderStore.Add(new e_commerce.Model.OrderList
        {
            Total = totalPrice,
            Status = status
        });

        CartStore.Clear();
    }
}
