# Shikshan Sanstha Sahkar Patpedhi — Desktop App
### WPF · C# (.NET 8) · SQLite

A complete desktop management system for an education cooperative society (patpedi)
with 10 schools and 100 members.

---

## Prerequisites

| Requirement | Version |
|---|---|
| Windows OS | 10 or 11 |
| .NET SDK | 8.0 or later |
| Visual Studio | 2022 (recommended) OR |
| VS Code | with C# Dev Kit extension |

Download .NET 8 SDK: https://dotnet.microsoft.com/download/dotnet/8

---

## Project Structure

```
PatpediApp/
├── PatpediApp.csproj          # Project file (.NET 8 WPF + SQLite)
├── App.xaml / App.xaml.cs     # Application entry, global styles, converters
├── MainWindow.xaml / .cs      # Shell: sidebar navigation + content area
│
├── Models/
│   ├── Member.cs              # Member model
│   └── Models.cs              # School, Loan, ShareTransaction, Expense, LoanHelper
│
├── Data/
│   └── Database.cs            # All SQLite operations (schema + seed + CRUD)
│
├── Helpers/
│   ├── Helpers.cs             # RelayCommand, BaseViewModel, value converters
│   ├── ExtraConverters.cs     # MonthIndex, IndentPad, BoldIfTotal, FYEndYear, InvBool
│   └── PctWidthConverter.cs   # Progress bar width calculator
│
├── ViewModels/
│   ├── ViewModels1.cs         # DashboardVM, MembersVM, LoansVM
│   └── ViewModels2.cs         # MonthlyVM, ExpensesVM, ReportsVM
│
└── Views/
    ├── ViewCodeBehinds.cs     # Minimal code-behinds for all UserControls
    ├── DashboardView.xaml     # Metrics, March collection, school-wise chart
    ├── MembersView.xaml       # Member list + add member form
    ├── LoansView.xaml         # Loan list + EMI schedule panel + new loan form
    ├── MonthlyView.xaml       # Per-member payment grid + EMI dues sidebar
    ├── ExpensesView.xaml      # Expense tracking with category totals
    └── ReportsView.xaml       # P&L, Balance Sheet, Trial Balance
```

---

## Build & Run

### Option A — Visual Studio 2022
1. Open `PatpediApp.csproj` in Visual Studio
2. Press **F5** (Debug) or **Ctrl+F5** (Run without debugging)
3. NuGet will automatically restore `Microsoft.Data.Sqlite`

### Option B — Command Line
```bash
cd PatpediApp
dotnet restore
dotnet run
```

### Option C — Publish a standalone EXE
```bash
dotnet publish -c Release -r win-x64 --self-contained true \
  -p:PublishSingleFile=true -o ./publish
```
This creates a single `PatpediApp.exe` you can distribute. No .NET install required.

---

## Data Storage

The SQLite database is stored at:
```
%APPDATA%\PatpediApp\patpedi.db
```
(e.g. `C:\Users\YourName\AppData\Roaming\PatpediApp\patpedi.db`)

- The DB is created automatically on first run
- Seed data (100 members, 5 loans, 22 months history) is inserted once
- All changes (new members, loans, payments, expenses) persist permanently
- To reset: delete `patpedi.db` — it will be re-seeded on next launch

---

## Modules

| Module | Features |
|---|---|
| **Dashboard** | 6 KPI cards, March 2026 collection progress bar, school-wise mini charts |
| **Members** | Full 100-member grid, search, school filter, add new member |
| **Loans** | Loan list, EMI schedule on click, new loan with live EMI preview, close loan |
| **Monthly** | Month/year selector, per-member paid/pending grid, mark all paid, EMI dues, month summary |
| **Expenses** | Category totals, add/delete expenses, full expense ledger |
| **Reports** | P&L Account, Balance Sheet (Assets/Liabilities), Trial Balance — switchable by FY |

---

## Key Business Logic

- **Share**: ₹1,000/member/month, tracked per month/year
- **Loans**: Reducing-balance EMI — `P × r × (1+r)^n / ((1+r)^n - 1)`
- **Reserves**: Surplus split 25% Reserve Fund + 75% General Reserve
- **P&L**: Interest income − Expenses = Net Surplus/(Deficit)
- **Balance Sheet**: Share Capital + Reserves = Loans Outstanding + Bank Balance
- **Trial Balance**: Automatically checks Dr = Cr and shows ✓/⚠ status

---

## Extending

**Add a new school**: `INSERT INTO Schools(Name) VALUES('New School Name')`

**Change interest rate**: Edit the `RatePA` field when creating a loan (default 12%)

**Add more expense categories**: Add to the `Categories` list in `ExpensesViewModel`

**Export to Excel/PDF**: Add `ClosedXML` (NuGet) for Excel, or `iTextSharp` for PDF

**Multi-user / network**: Replace `Microsoft.Data.Sqlite` with `Npgsql` (PostgreSQL)
or `MySql.Data` for a shared network database

---

## Dependencies

| Package | Version | Purpose |
|---|---|---|
| `Microsoft.Data.Sqlite` | 8.0.0 | SQLite database access |

All other code uses .NET 8 built-ins (WPF, LINQ, Collections).
