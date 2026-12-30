using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Console.Write("Application date (DD/MM/YYYY): ");
DateTime appDate = DateTime.ParseExact(Console.ReadLine()!.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Full name: ");
string rawName = Console.ReadLine() ?? "";

Console.Write("National ID: ");
string nationalId = (Console.ReadLine() ?? "").Trim();

Console.Write("Email: ");
string email = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

Console.Write("Date of birth (DD/MM/YYYY): ");
DateTime dob = DateTime.ParseExact(Console.ReadLine()!.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Employment start date (DD/MM/YYYY): ");
DateTime empStart = DateTime.ParseExact(Console.ReadLine()!.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Monthly net income: ");
decimal income = decimal.Parse(Console.ReadLine()!.Trim(), CultureInfo.InvariantCulture);

Console.Write("Monthly living expenses: ");
decimal expenses = decimal.Parse(Console.ReadLine()!.Trim(), CultureInfo.InvariantCulture);

Console.Write("Existing monthly debt payments: ");
decimal existingDebt = decimal.Parse(Console.ReadLine()!.Trim(), CultureInfo.InvariantCulture);

Console.Write("Requested financing amount: ");
decimal requestedAmount = decimal.Parse(Console.ReadLine()!.Trim(), CultureInfo.InvariantCulture);

Console.Write("Financing duration (months): ");
int durationMonths = int.Parse(Console.ReadLine()!.Trim(), CultureInfo.InvariantCulture);

Console.Write("Annual interest rate (%): ");
decimal annualRatePercent = decimal.Parse(Console.ReadLine()!.Trim(), CultureInfo.InvariantCulture);

// 2.1 Validation in exact required order
bool idIsValid = nationalId.Length == 14;
if (idIsValid)
{
    for (int i = 0; i < nationalId.Length; i++)
    {
        if (!char.IsDigit(nationalId[i]))
        {
            idIsValid = false;
            break;
        }
    }
}

if (!idIsValid)
{
    Console.WriteLine("Error: National identification number must contain exactly 14 digits.");
    return;
}

if (dob > appDate)
{
    Console.WriteLine("Error: Date of birth cannot be in the future.");
    return;
}

if (empStart > appDate)
{
    Console.WriteLine("Error: Employment start date cannot be in the future.");
    return;
}

if (empStart < dob)
{
    Console.WriteLine("Error: Employment start date cannot be earlier than the date of birth.");
    return;
}

if (income <= 0m)
{
    Console.WriteLine("Error: Monthly net income must be greater than zero.");
    return;
}

if (expenses < 0m)
{
    Console.WriteLine("Error: Monthly living expenses cannot be negative.");
    return;
}

if (existingDebt < 0m)
{
    Console.WriteLine("Error: Existing monthly debt payments cannot be negative.");
    return;
}

if (requestedAmount <= 0m)
{
    Console.WriteLine("Error: Requested financing amount must be greater than zero.");
    return;
}

if (durationMonths <= 0)
{
    Console.WriteLine("Error: Financing duration must be greater than zero.");
    return;
}

if (annualRatePercent < 0m)
{
    Console.WriteLine("Error: Annual interest rate cannot be negative.");
    return;
}

// Formatting customer profile
string cleanName = "";
bool newWord = true;
string trimmedName = rawName.Trim();
for (int i = 0; i < trimmedName.Length; i++)
{
    char c = trimmedName[i];
    if (char.IsWhiteSpace(c))
    {
        if (!newWord)
        {
            cleanName += " ";
            newWord = true;
        }
    }
    else
    {
        cleanName += newWord ? char.ToUpperInvariant(c) : char.ToLowerInvariant(c);
        newWord = false;
    }
}

int atIndex = email.IndexOf('@');
string emailProvider = atIndex >= 0 ? email.Substring(atIndex + 1) : "";
string lastFourId = nationalId.Substring(10, 4);
string maskedId = "**********" + lastFourId;
string customerRef = $"LN-{appDate:yyyyMMdd}-{lastFourId}";

int ageYears = appDate.Year - dob.Year;
if (appDate.Month < dob.Month || (appDate.Month == dob.Month && appDate.Day < dob.Day))
{
    ageYears--;
}

int empMonths = (appDate.Year - empStart.Year) * 12 + (appDate.Month - empStart.Month);
if (appDate.Day < empStart.Day)
{
    empMonths--;
}

// 2.3 Financing plans & comparison
decimal annualRate = annualRatePercent / 100m;
decimal monthlyRate = annualRate / 12m;

decimal flatTotalInterest = Math.Round(requestedAmount * annualRate * durationMonths / 12m, 2, MidpointRounding.AwayFromZero);
decimal flatTotalRepayment = Math.Round(requestedAmount + flatTotalInterest, 2, MidpointRounding.AwayFromZero);
decimal flatInstallment = Math.Round(flatTotalRepayment / durationMonths, 2, MidpointRounding.AwayFromZero);

decimal reducingInstallment;
if (monthlyRate == 0m)
{
    reducingInstallment = Math.Round(requestedAmount / durationMonths, 2, MidpointRounding.AwayFromZero);
}
else
{
    double rDouble = (double)monthlyRate;
    double factor = Math.Pow(1.0 + rDouble, durationMonths);
    decimal rawReducingInstallment = requestedAmount * monthlyRate * (decimal)factor / (decimal)(factor - 1.0);
    reducingInstallment = Math.Round(rawReducingInstallment, 2, MidpointRounding.AwayFromZero);
}

// Simulate schedule once to get exact reducing total interest and repayment
decimal simBalance = requestedAmount;
decimal reducingTotalInterest = 0m;
decimal reducingTotalRepayment = 0m;
for (int m = 1; m <= durationMonths; m++)
{
    decimal interest = Math.Round(simBalance * monthlyRate, 2, MidpointRounding.AwayFromZero);
    decimal payment;
    decimal principal;

    if (m == durationMonths)
    {
        payment = Math.Round(simBalance + interest, 2, MidpointRounding.AwayFromZero);
        principal = simBalance;
        simBalance = 0m;
    }
    else
    {
        payment = reducingInstallment;
        principal = payment - interest;
        simBalance = Math.Round(simBalance - principal, 2, MidpointRounding.AwayFromZero);
    }

    reducingTotalInterest += interest;
    reducingTotalRepayment += payment;
}
reducingTotalInterest = Math.Round(reducingTotalInterest, 2, MidpointRounding.AwayFromZero);
reducingTotalRepayment = Math.Round(reducingTotalRepayment, 2, MidpointRounding.AwayFromZero);

decimal diffInstallment = Math.Abs(flatInstallment - reducingInstallment);
decimal diffInterest = Math.Abs(flatTotalInterest - reducingTotalInterest);
decimal diffRepayment = Math.Abs(flatTotalRepayment - reducingTotalRepayment);

string lowerCostPlan;
if (flatTotalRepayment < reducingTotalRepayment)
{
    lowerCostPlan = "Flat Interest";
}
else if (reducingTotalRepayment < flatTotalRepayment)
{
    lowerCostPlan = "Reducing Balance";
}
else
{
    lowerCostPlan = "Both cost the same";
}

// 2.2 Financial assessment (using reducing installment)
decimal disposableIncome = income - expenses - existingDebt;
decimal currentDtiExact = (existingDebt / income) * 100m;
decimal totalDebtAfter = existingDebt + reducingInstallment;
decimal updatedDtiExact = (totalDebtAfter / income) * 100m;
decimal remainingIncome = income - expenses - totalDebtAfter;

// 2.4 Eligibility & risk
string reasons = "";
if (ageYears < 21 || ageYears > 60)
{
    reasons += "- Customer age must be between 21 and 60 years.\n";
}
if (income < 5000m)
{
    reasons += "- Monthly net income must be at least 5,000.00 EGP.\n";
}
if (empMonths < 6)
{
    reasons += "- Employment duration must be at least 6 completed months.\n";
}
if (durationMonths < 6 || durationMonths > 60)
{
    reasons += "- Financing duration must be between 6 and 60 months.\n";
}
if (requestedAmount > 500000m)
{
    reasons += "- Requested financing amount must not exceed 500,000.00 EGP.\n";
}
if (updatedDtiExact > 40m)
{
    reasons += "- Updated debt-to-income ratio must not exceed 40.00%.\n";
}
if (remainingIncome < 2000m)
{
    reasons += "- Remaining monthly income must be at least 2,000.00 EGP.\n";
}

bool approved = reasons.Length == 0;
string decision = approved ? "APPROVED" : "REJECTED";

string riskLevel;
if (updatedDtiExact <= 20m)
{
    riskLevel = "Low Risk";
}
else if (updatedDtiExact <= 30m)
{
    riskLevel = "Medium Risk";
}
else if (updatedDtiExact <= 40m)
{
    riskLevel = "High Risk";
}
else
{
    riskLevel = "Unacceptable Risk";
}

// Payment dates helper logic (inline, no custom methods)
int origDay = appDate.Day;
int firstYear = appDate.Year + (appDate.Month == 12 ? 1 : 0);
int firstMonth = appDate.Month == 12 ? 1 : appDate.Month + 1;
int firstDaysInMonth = DateTime.DaysInMonth(firstYear, firstMonth);
DateTime firstPaymentDate = new DateTime(firstYear, firstMonth, Math.Min(origDay, firstDaysInMonth));

int finalYear = appDate.Year + ((appDate.Month + durationMonths - 1) / 12);
int finalMonth = ((appDate.Month + durationMonths - 1) % 12) + 1;
int finalDaysInMonth = DateTime.DaysInMonth(finalYear, finalMonth);
DateTime finalPaymentDate = new DateTime(finalYear, finalMonth, Math.Min(origDay, finalDaysInMonth));

// 2.6 Final Financing Report
Console.WriteLine();
Console.WriteLine("SMART LOAN MANAGEMENT SYSTEM FINANCING REPORT");
Console.WriteLine($"Customer Reference : {customerRef}");
Console.WriteLine($"Application Date   : {appDate:dd/MM/yyyy}");

Console.WriteLine();
Console.WriteLine("CUSTOMER PROFILE");
Console.WriteLine($"Full Name          : {cleanName}");
Console.WriteLine($"National ID        : {maskedId}");
Console.WriteLine($"Email              : {email}");
Console.WriteLine($"Email Provider     : {emailProvider}");
Console.WriteLine($"Date of Birth      : {dob:dd/MM/yyyy}");
Console.WriteLine($"Age                : {ageYears} years");
Console.WriteLine($"Employment Start   : {empStart:dd/MM/yyyy}");
Console.WriteLine($"Employment Duration: {empMonths} months");

Console.WriteLine();
Console.WriteLine("REQUESTED FINANCING");
Console.WriteLine($"Financing Amount   : {requestedAmount:N2} EGP");
Console.WriteLine($"Financing Duration : {durationMonths} months");
Console.WriteLine($"Annual Interest Rate: {annualRatePercent:N2}%");

Console.WriteLine();
Console.WriteLine("FINANCIAL POSITION");
Console.WriteLine($"Monthly Net Income           : {income:N2} EGP");
Console.WriteLine($"Monthly Living Expenses      : {expenses:N2} EGP");
Console.WriteLine($"Existing Monthly Debt        : {existingDebt:N2} EGP");
Console.WriteLine($"Disposable Income Before Loan : {disposableIncome:N2} EGP");
Console.WriteLine($"Current Debt-to-Income Ratio : {currentDtiExact:N2}%");
Console.WriteLine($"Total Monthly Debt After Loan: {totalDebtAfter:N2} EGP");
Console.WriteLine($"Updated Debt-to-Income Ratio : {updatedDtiExact:N2}%");
Console.WriteLine($"Remaining Monthly Income     : {remainingIncome:N2} EGP");

Console.WriteLine();
Console.WriteLine("FINANCING PLANS COMPARISON (EGP)");
Console.WriteLine($"Monthly Installment : Flat {flatInstallment:N2} | Reducing {reducingInstallment:N2} | Diff {diffInstallment:N2}");
Console.WriteLine($"Total Interest      : Flat {flatTotalInterest:N2} | Reducing {reducingTotalInterest:N2} | Diff {diffInterest:N2}");
Console.WriteLine($"Total Repayment     : Flat {flatTotalRepayment:N2} | Reducing {reducingTotalRepayment:N2} | Diff {diffRepayment:N2}");
Console.WriteLine($"Lower Total Cost    : {lowerCostPlan}");

Console.WriteLine();
Console.WriteLine("RISK AND ELIGIBILITY");
Console.WriteLine($"Risk Classification : {riskLevel}");
Console.WriteLine($"Application Decision: {decision}");

if (!approved)
{
    Console.WriteLine("Rejection Reasons:");
    Console.Write(reasons.TrimEnd('\n'));
    Console.WriteLine();
}
else
{
    Console.WriteLine($"First Payment Date  : {firstPaymentDate:dd/MM/yyyy}");
    Console.WriteLine($"Final Payment Date  : {finalPaymentDate:dd/MM/yyyy}");
    Console.WriteLine();
    Console.WriteLine("MONTHLY REPAYMENT SCHEDULE (REDUCING BALANCE, EGP)");
    Console.WriteLine("No.  Due Date    Opening     Payment     Interest    Principal   Closing");

    decimal openBal = requestedAmount;
    for (int m = 1; m <= durationMonths; m++)
    {
        int y = appDate.Year + ((appDate.Month + m - 1) / 12);
        int mo = ((appDate.Month + m - 1) % 12) + 1;
        int dim = DateTime.DaysInMonth(y, mo);
        DateTime dueDate = new DateTime(y, mo, Math.Min(origDay, dim));

        decimal interest = Math.Round(openBal * monthlyRate, 2, MidpointRounding.AwayFromZero);
        decimal payment;
        decimal principal;
        decimal closeBal;

        if (m == durationMonths)
        {
            payment = Math.Round(openBal + interest, 2, MidpointRounding.AwayFromZero);
            principal = openBal;
            closeBal = 0.00m;
        }
        else
        {
            payment = reducingInstallment;
            principal = payment - interest;
            closeBal = Math.Round(openBal - principal, 2, MidpointRounding.AwayFromZero);
        }

        Console.WriteLine($"{m,-4} {dueDate:dd/MM/yyyy}  {openBal,10:N2}  {payment,10:N2}  {interest,10:N2}  {principal,10:N2}  {closeBal,10:N2}");
        openBal = closeBal;
    }
}