using System.Globalization;

namespace e_commerce.Views.Popup;

public partial class PaymentCalculatorPopup : CommunityToolkit.Maui.Views.Popup
{
    private readonly decimal costAmount;

    public event EventHandler? PaymentAccepted;

    public PaymentCalculatorPopup(decimal costAmount)
    {
        InitializeComponent();

        this.costAmount = costAmount;
        CostAmountLabel.Text = $"Cost Amount: {costAmount:C}";
        ReturnAmountLabel.Text = "Return Amount: $0.00";
    }

    private void OnPayAmountChanged(object sender, TextChangedEventArgs e)
    {
        if (!TryGetPayAmount(out var payAmount))
        {
            ReturnAmountLabel.Text = "Return Amount: $0.00";
            return;
        }

        var returnAmount = payAmount - costAmount;
        ReturnAmountLabel.Text = $"Return Amount: {returnAmount:C}";
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await CloseAsync();
    }

    private async void OnConfirmPaidClicked(object sender, EventArgs e)
    {
        if (!TryGetPayAmount(out var payAmount))
        {
            ShowError("Enter pay amount.");
            return;
        }

        if (payAmount < costAmount)
        {
            ShowError("Pay amount is less than cost amount.");
            return;
        }

        await CloseAsync();
        PaymentAccepted?.Invoke(this, EventArgs.Empty);
    }

    private bool TryGetPayAmount(out decimal payAmount)
    {
        var text = PayAmountEntry.Text;

        return decimal.TryParse(text, NumberStyles.Currency, CultureInfo.CurrentCulture, out payAmount)
            || decimal.TryParse(text, NumberStyles.Currency, CultureInfo.InvariantCulture, out payAmount);
    }

    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }
}
