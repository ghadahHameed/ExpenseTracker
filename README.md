# Expense Tracker

**A C# console application for tracking daily and monthly expenses against your salary.**

[العربية](README.ar.md)

Expense Tracker helps you see where your money goes. You record each expense with its date, amount and category, and the app separates daily from monthly spending, totals both, and shows how much of your salary remains. Every expense is saved to a CSV file and reloaded automatically the next time you open the app.

---

## Features

### Expense Recording
- Add expenses as **daily** or **monthly**, each with a date, description, amount and category.
- Dates use the Gregorian `dd/MM/yyyy` format and are parsed with an invariant culture, so they read the same on any system language.

### Budget Calculation
- Totals daily and monthly expenses separately, then combines them.
- Subtracts total spending from the user's salary to show the **remaining balance**.

### Expense History
- Lists every recorded expense with its type, date, amount and category.

### Persistent Storage
- Expenses are written to a **CSV file** after every new entry.
- Saved expenses are loaded automatically at startup, so no data is lost between sessions.

### Input Validation
- Names must be non-empty and contain no digits.
- Salary input is checked with `double.TryParse` and requested again until it is valid.
- Invalid expense details are caught and reported without stopping the app.

---

## Design

The app is built with object-oriented principles:

| Class | Role |
|---|---|
| `User` | Holds the user's name and salary, with encapsulated fields and accessor methods |
| `Transaction` | Represents one expense: date, description, amount, category and type |
| `ExpenseTracker` | Inherits from `User` and manages the expense list, CSV storage and budget calculations |
| `Program` | Entry point: collects user details and runs the interactive menu |

---

## Tech Stack

| | |
|---|---|
| **Language** | C# |
| **Framework** | .NET Framework 4.7.2 |
| **App type** | Console application |
| **Storage** | CSV file (`System.IO`) |
| **Data handling** | LINQ, `System.Globalization` |
