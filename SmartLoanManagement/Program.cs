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

// Validation in exact required order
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

// Formatting name (Title Case, single spaces) without arrays/collections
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
string maskedId = "****" + lastFourId;
string customerRef = $"LN-{appDate:yyyyMMdd}-{lastFourId}";

// Completed age in years
int ageYears = appDate.Year - dob.Year;
if (appDate.Month < dob.Month || (appDate.Month == dob.Month && appDate.Day < dob.Day))
{
    ageYears--;
}

// Completed employment duration in months
int empMonths = (appDate.Year - empStart.Year) * 12 + (appDate.Month - empStart.Month);
if (appDate.Day < empStart.Day)
{
    empMonths--;
}

Console.WriteLine();
Console.WriteLine($"Customer Reference : {customerRef}");
Console.WriteLine($"Application Date   : {appDate:dd/MM/yyyy}");
Console.WriteLine($"Full Name          : {cleanName}");
Console.WriteLine($"National ID        : {maskedId}");
Console.WriteLine($"Email              : {email}");
Console.WriteLine($"Email Provider     : {emailProvider}");
Console.WriteLine($"Date of Birth      : {dob:dd/MM/yyyy}");
Console.WriteLine($"Age                : {ageYears} years");
Console.WriteLine($"Employment Start   : {empStart:dd/MM/yyyy}");
Console.WriteLine($"Employment Duration: {empMonths} months");