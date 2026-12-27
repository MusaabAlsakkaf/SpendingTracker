using System.Globalization;
using SpendingTracker;

var folder = Directory.CreateTempSubdirectory("spending-checks-");
var path = Path.Combine(folder.FullName, "expenses.json");
var originalCulture = CultureInfo.CurrentCulture;
int passed = 0;

void Check(bool condition, string description)
{
    if (!condition)
    {
        throw new InvalidOperationException(description);
    }

    passed++;
    Console.WriteLine($"PASS  {description}");
}

Expense Sample(decimal amount) => new()
{
    Amount = amount,
    Category = "Food",
    Date = new DateTime(2025, 11, 10)
};

try
{
    CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-MY");
    Check(Expense.TryParseAmount(" 12.35 ", out var amount) && amount == 12.35m, "Parse ringgit and sen");
    foreach (string input in new[] { "", " ", "zero", "0", "-1", "1.234", "12,35", "1e2" })
    {
        Check(!Expense.TryParseAmount(input, out _), $"Reject invalid input [{input}]");
    }

    CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
    Check(Expense.TryParseAmount("12,35", out amount) && amount == 12.35m, "Local decimal comma");
    Check(!Expense.TryParseAmount("12.35", out _), "Reject separator from a different locale");

    Check(ExpenseStorage.TryLoad(path) && ExpenseStorage.Total == 0, "First start");
    Check(!ExpenseStorage.TryAdd(new Expense { Amount = 1m, Date = DateTime.Today }), "Missing category");
    Check(!ExpenseStorage.TryAdd(Sample(0m)), "Reject nonpositive records");
    Check(ExpenseStorage.TryAdd(Sample(12.35m)), "First save");
    Check(ExpenseStorage.TryAdd(Sample(7.65m)) && ExpenseStorage.Total == 20m, "Decimal total");
    Check(ExpenseStorage.TryLoad(path) && ExpenseStorage.Expenses.Count == 2, "Read both saved records");
    var first = ExpenseStorage.Expenses[0];
    Check(first.Date == Sample(0).Date && first.Category == "Food" && first.Amount == 12.35m, "JSON round trip");
    Check(!ExpenseStorage.TryDelete(Sample(12.35m)), "Only the selected record can be deleted");

    if (OperatingSystem.IsWindows())
    {
        using var locked = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None);
        Check(!ExpenseStorage.TryAdd(Sample(10m)), "Locked file blocks writes");
        Check(!ExpenseStorage.TryDelete(first), "Locked file blocks deletion");
        Check(ExpenseStorage.Total == 20m, "A failed write leaves the collection unchanged");
    }

    Check(ExpenseStorage.TryDelete(first) && ExpenseStorage.Total == 7.65m, "Delete and recalculate");
    Check(ExpenseStorage.TryLoad(path) && ExpenseStorage.Total == 7.65m, "Deletion persists");
    Check(ExpenseStorage.TryAdd(Sample(7.65m)), "Two identical expenses are allowed");
    Check(ExpenseStorage.TryDelete(ExpenseStorage.Expenses[1]) && ExpenseStorage.Expenses.Count == 1,
        "Deleting a duplicate removes only one record");

    string goodJson = File.ReadAllText(path);
    foreach (var invalid in new[] { "[{", "null", "[null]", "[{}]", "{}" })
    {
        File.WriteAllText(path, invalid);
        Check(!ExpenseStorage.TryLoad(path), $"Detect invalid data {invalid}");
        Check(!ExpenseStorage.TryAdd(Sample(3m)) && File.ReadAllText(path) == invalid,
            "Refuse to overwrite unreadable data");
    }

    File.WriteAllText(path, goodJson);
    Check(ExpenseStorage.TryLoad(path) && ExpenseStorage.Total == 7.65m, "Reload after repair");
    Check(ExpenseStorage.TryDelete(ExpenseStorage.Expenses[0]) && ExpenseStorage.Total == 0m, "Remove last item");
    Check(ExpenseStorage.TryAdd(Sample(decimal.MaxValue)), "Largest decimal amount");
    Check(!ExpenseStorage.TryAdd(Sample(1m)), "Prevent total overflow");
    Check(!Directory.EnumerateFiles(folder.FullName, "*.tmp").Any(), "No leftover temporary writes");
    Console.WriteLine($"{passed} checks passed.");
}
finally
{
    CultureInfo.CurrentCulture = originalCulture;
    File.Delete(path);
    folder.Delete();
}
