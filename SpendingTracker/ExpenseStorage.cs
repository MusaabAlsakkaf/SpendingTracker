using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.Json;

namespace SpendingTracker;

public class Expense
{
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }

    public bool IsValid(decimal currentTotal) =>
        !string.IsNullOrWhiteSpace(Category) && Date != default &&
        IsValidAmount(Amount) && Amount <= decimal.MaxValue - currentTotal;

    private static bool IsValidAmount(decimal amount) =>
        amount > 0 && amount == decimal.Round(amount, 2);

    public static bool TryParseAmount(string? text, out decimal amount)
    {
        // A thousands separator can turn a mistyped decimal into a much larger expense.
        var culture = CultureInfo.CurrentCulture;
        return decimal.TryParse(text?.Trim(), NumberStyles.AllowDecimalPoint, culture, out amount)
            && IsValidAmount(amount);
    }
}

public static class ExpenseStorage
{
    private static string? filePath;
    private static readonly ObservableCollection<Expense> items = new();

    public static ReadOnlyObservableCollection<Expense> Expenses { get; } = new(items);
    public static decimal Total => items.Sum(expense => expense.Amount);

    public static bool TryLoad(string path)
    {
        filePath = null;
        try
        {
            var saved = ExpenseFileStorage.Load(path);
            items.Clear();
            foreach (var expense in saved)
            {
                items.Add(expense);
            }

            filePath = path;
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            // Keep editing disabled so an unreadable file cannot be replaced with an empty list.
            return false;
        }
    }

    public static bool TryAdd(Expense expense)
    {
        if (!expense.IsValid(Total))
        {
            return false;
        }

        var updated = new List<Expense>(items) { expense };
        if (!TrySave(updated))
        {
            return false;
        }

        items.Add(expense);
        return true;
    }

    public static bool TryDelete(Expense expense)
    {
        var updated = new List<Expense>(items);
        if (!updated.Remove(expense) || !TrySave(updated))
        {
            return false;
        }

        items.Remove(expense);
        return true;
    }

    private static bool TrySave(List<Expense> updated)
    {
        if (filePath is null)
        {
            return false;
        }

        try
        {
            ExpenseFileStorage.Save(filePath, updated);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }
}
