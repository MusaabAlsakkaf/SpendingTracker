namespace SpendingTracker;

public partial class ViewSummaryPage : ContentPage
{
    public ViewSummaryPage()
    {
        InitializeComponent();
        ExpenseList.ItemsSource = ExpenseStorage.Expenses;
        UpdateTotal();
    }

    private void UpdateTotal()
    {
        TotalLabel.Text = $"Total spent  ·  RM {ExpenseStorage.Total:F2}";
    }

    private async void OnDelete(object sender, EventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Expense expense })
        {
            return;
        }

        if (!ExpenseStorage.TryDelete(expense))
        {
            await DisplayAlert("Could not delete", "The expense is still saved. Please try again.", "OK");
            return;
        }

        UpdateTotal();
    }
}
