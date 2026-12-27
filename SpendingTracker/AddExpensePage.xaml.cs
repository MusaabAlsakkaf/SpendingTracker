namespace SpendingTracker;

public partial class AddExpensePage : ContentPage
{
    public AddExpensePage()
    {
        InitializeComponent();
        DatePick.Date = DateTime.Today;
    }

    private async void SaveClicked(object sender, EventArgs e)
    {
        if (!SaveButton.IsEnabled)
        {
            return;
        }

        SaveButton.IsEnabled = false;
        try
        {
            if (!Expense.TryParseAmount(AmountEntry.Text, out decimal amount))
            {
                await DisplayAlert("Invalid amount", "Enter a positive amount with up to two decimal places.", "OK");
                return;
            }

            if (CategoryPicker.SelectedItem is not string category)
            {
                await DisplayAlert("Category required", "Select a category for this expense.", "OK");
                return;
            }

            var expense = new Expense { Category = category, Amount = amount, Date = DateTime.SpecifyKind(DatePick.Date, DateTimeKind.Unspecified) };
            if (!ExpenseStorage.TryAdd(expense))
            {
                await DisplayAlert("Could not save", "Check the amount and available storage, then try again.", "OK");
                return;
            }

            await DisplayAlert("Saved", "Expense saved.", "OK");
            await Navigation.PopAsync();
        }
        finally
        {
            SaveButton.IsEnabled = true;
        }
    }
}
