# SpendingTracker

A small .NET MAUI application for recording daily expenses in Malaysian ringgit. Each expense has a category, an amount and a date. The summary lists every entry and shows the running total.

| Home | Add an expense | Summary |
| --- | --- | --- |
| <img src="docs/home.png" width="230" alt="Home screen with the three navigation buttons"> | <img src="docs/add.png" width="230" alt="Study expense for RM 15.50"> | <img src="docs/summary.png" width="230" alt="Three example expenses totaling RM 35.50"> |

Captured on an Android 15 emulator with fictional expenses.

## Project background

This was my individual university mobile development project. The portfolio edition adds validation, file recovery safeguards, desktop deletion, original wallet artwork, tests and documentation after submission.

## Run locally

Use Visual Studio 2022 with the .NET MAUI workload and .NET 9 SDK on Windows. Open a fresh checkout so generated resources are rebuilt. The tested environment used SDK 9.0.308 and MAUI 9.0.111. Android builds used JDK 17 and Android SDK 35. The app icon and splash artwork are SVG resources built by MAUI.

1. Open [SpendingTracker.sln](SpendingTracker.sln) in Visual Studio and allow NuGet to restore the packages.
2. Select **Windows Machine** or a configured Android emulator.
3. Choose **Debug** and press **F5**. The app opens on the home screen.

Alternatively, from the repository root on Windows, run the following commands in PowerShell.

```powershell
dotnet restore .\SpendingTracker.sln
dotnet build .\SpendingTracker\SpendingTracker.csproj -f net9.0-windows10.0.19041.0 -t:Run
```

For Android, select an Android 15 emulator in Visual Studio or build from the repository root with the Android SDK and JDK installed.

```powershell
dotnet build .\SpendingTracker\SpendingTracker.csproj -f net9.0-android
```

No server, account, API key or database service is required. Windows and Android were tested. The original iOS and Mac Catalyst targets remain in the project and have not been tested here.

## Try it

Choose **Add Expense**, enter a positive amount using the device's decimal separator and select Food, Transport, Bills, Study or Leisure. Choose a date and save. Open **View Summary** to see the total. Swipe left on Android to reveal **Delete**, or use the **Delete** button on Windows. Deleting an entry takes effect immediately.

## Code and storage

- [MainPage](SpendingTracker/MainPage.xaml.cs) loads saved data and navigates between pages.
- [AddExpensePage](SpendingTracker/AddExpensePage.xaml.cs) validates the form and saves an expense.
- [ExpenseStorage](SpendingTracker/ExpenseStorage.cs) maintains the observable list and calculates the total using C# `decimal` values.
- [ExpenseFileStorage](SpendingTracker/ExpenseFileStorage.cs) reads and writes JSON with `System.Text.Json`.
- [ViewSummaryPage](SpendingTracker/ViewSummaryPage.xaml) binds the list to a XAML `CollectionView`.

The app stores `SpendingTracker.Portfolio/expenses.json` under the platform's app data directory. This edition starts separately from the university build. It keeps one local file with no application-level encryption or cloud sync. Use sample data for demonstrations.

If the file is unreadable, the app pauses editing. Preserve a copy of the file before attempting repair. Restore a known good copy or resolve the access problem, then choose **Try again**. The app does not create historical backups.

## Run the checks

The console checks link the application's actual storage code. They use a temporary directory and require the .NET 9 SDK only.

```powershell
dotnet run --project .\tests\SpendingTracker.Checks.csproj
```

They cover amount parsing, totals, persistence, individual deletion, invalid input and protection against damaged files. Windows also runs file-lock checks.

See [third-party notices](THIRD_PARTY_NOTICES.md) for font, template and artwork information.
