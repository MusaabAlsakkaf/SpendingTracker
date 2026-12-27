namespace SpendingTracker;

public partial class MainPage : ContentPage
{
    private bool loaded;

    public MainPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (!loaded)
        {
            LoadExpenses();
        }
    }

    private void LoadExpenses()
    {
        try
        {
            string folder = Path.Combine(FileSystem.AppDataDirectory, "SpendingTracker.Portfolio");
            Directory.CreateDirectory(folder);
            loaded = ExpenseStorage.TryLoad(Path.Combine(folder, "expenses.json"));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            loaded = false;
        }

        AddButton.IsEnabled = SummaryButton.IsEnabled = loaded;
        StorageWarning.IsVisible = !loaded;
    }

    private void RetryClicked(object sender, EventArgs e)
    {
        LoadExpenses();
    }

    private async void OnAddExpenseClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddExpensePage());
    }

    private async void OnViewSummaryClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ViewSummaryPage());
    }

    private async void OnAboutClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AboutPage());
    }
}
