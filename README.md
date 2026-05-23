# Sage 50 Automation

Automated UI testing and operations for Sage 50 Accounting using FlaUI.

## Project Structure

```
Sage50Automation/
├── Program.cs                    # Main entry point with menu
├── Sage50Helper.cs              # Common utility methods
├── CreateNewCompany.cs          # Create new company operation
├── OpenExistingCompany.cs       # Open existing company operation
└── OpenJobEstimatesReport.cs    # Open Job Estimates report operation
```

## How to Run

### Option 1: Interactive Menu (Recommended)
```powershell
cd C:\Users\sarahmanpri\Documents\Sage_Automation_FlaUI\Sage50Automation
dotnet run
```

This will show you a menu:
```
=== Sage 50 Automation ===

Select an operation:
1. Create New Company
2. Open Existing Company
3. Open Existing Company + Job Estimates Report
4. Exit

Enter your choice (1-4):
```

### Option 2: Run Specific Operations Programmatically

You can also call specific operations directly in code:

```csharp
// Create new company
CreateNewCompany.Run();

// Open existing company
using (var automation = new UIA3Automation())
{
    var companyWindow = OpenExistingCompany.Run(automation);
}

// Open company and Job Estimates report
using (var automation = new UIA3Automation())
{
    var companyWindow = OpenExistingCompany.Run(automation);
    OpenJobEstimatesReport.Run(companyWindow, automation);
}
```

## Operations

### 1. Create New Company
- Launches Sage 50
- Clicks "Create a New Company" button
- Opens the company creation wizard
- Waits for manual input

### 2. Open Existing Company
- Launches Sage 50
- Opens "Bellwether Garden Supply" company
- Returns the company window for further operations

### 3. Open Job Estimates Report
- Requires an open company window
- Navigates: Reports & Forms → Jobs → Job Reports
- Selects and opens "Job Estimates" report

## Configuration

Company names are configured in `Sage50Helper.cs`:
```csharp
public static readonly string[] CompanyNames = { "Bellwether Garden Supply", "Bellweather Garden Supply" };
```

Sage 50 installation path:
```csharp
public const string Sage50Path = @"C:\Program Files (x86)\Sage\Peachtree\Peachw.exe";
```

## Adding New Operations

1. Create a new `.cs` file (e.g., `MyNewOperation.cs`)
2. Add a static `Run()` method
3. Use `Sage50Helper` for common utilities
4. Add the operation to the menu in `Program.cs`

Example:
```csharp
public static class MyNewOperation
{
    public static void Run()
    {
        // Your automation code here
    }
}
```
