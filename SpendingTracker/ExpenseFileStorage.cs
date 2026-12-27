using System.Text.Json;
using System.Text.Json.Serialization;

namespace SpendingTracker;

internal static class ExpenseFileStorage
{
    public static List<Expense> Load(string path)
    {
        string json;
        try
        {
            json = File.ReadAllText(path);
        }
        catch (FileNotFoundException)
        {
            return new List<Expense>();
        }

        var expenses = JsonSerializer.Deserialize(json, ExpenseJsonContext.Default.ListExpense)
            ?? throw new JsonException("Expected a list of expenses.");

        decimal total = 0;
        foreach (var expense in expenses)
        {
            if (expense is null || !expense.IsValid(total))
            {
                throw new JsonException("Invalid expense record.");
            }

            total += expense.Amount;
        }

        return expenses;
    }

    public static void Save(string path, List<Expense> expenses)
    {
        // Finish the write beside the original before replacing the last good file.
        string temporaryPath = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            string json = JsonSerializer.Serialize(expenses, ExpenseJsonContext.Default.ListExpense);
            File.WriteAllText(temporaryPath, json);
            File.Move(temporaryPath, path, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }
}

[JsonSerializable(typeof(List<Expense>))]
internal partial class ExpenseJsonContext : JsonSerializerContext
{
}
