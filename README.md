# Banking Applications (C# Fundamentals)

Two C# (.NET 10) console applications built as part of the Simulation Academy .NET Diploma – Cycle 1.

## Projects

### 1. Bank ATM System (`BankAtm`)
A single-session ATM console simulation featuring:
- PIN authentication (3 attempts).
- Balance inquiry, cash withdrawal (with daily limit and banknote tracking), and cash deposit.
- End-of-session summary.

### 2. Smart Loan Management System (`SmartLoanManagement`)
A single-application loan assessment console tool featuring:
- Customer input validation and profile formatting.
- Financial position analysis (disposable income, debt-to-income ratio, remaining income).
- Comparison between Flat Interest and Reducing Balance plans.
- Eligibility decision, risk classification, and full monthly repayment schedule for approved loans.

## How to Run

Make sure you have the **.NET 10 SDK** installed, then run either project from the repository root:

```bash
# Run Bank ATM System
dotnet run --project BankAtm/BankAtm.csproj

# Run Smart Loan Management System
dotnet run --project SmartLoanManagement/SmartLoanManagement.csproj