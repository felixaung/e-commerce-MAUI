namespace e_commerce.Views;

public partial class OrderDialog : ContentView
{
    public event EventHandler? CancelRequested;
    public event EventHandler? OkRequested;

	public OrderDialog()
	{
		InitializeComponent();
	}

    private void OnCancelClicked(object sender, EventArgs e)
    {
        CancelRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnOkClicked(object sender, EventArgs e)
    {
        OkRequested?.Invoke(this, EventArgs.Empty);
    }
}
