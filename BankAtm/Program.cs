using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

const string CorrectPin = "1234";
const decimal OpeningBalance = 15000m;

decimal balance = OpeningBalance;
int attemptsLeft = 3;
bool authenticated = false;

while (attemptsLeft > 0)
{
    Console.Write("Enter PIN: ");
    string? inputPin = Console.ReadLine();

    if (inputPin == CorrectPin)
    {
        authenticated = true;
        break;
    }

    attemptsLeft--;
    Console.WriteLine($"Wrong PIN. Attempts left: {attemptsLeft}");
}

if (!authenticated)
{
    Console.WriteLine("Access blocked. Too many wrong attempts.");
    return;
}

bool running = true;
while (running)
{
    Console.WriteLine();
    Console.WriteLine("1. Check Balance");
    Console.WriteLine("2. Withdraw Cash");
    Console.WriteLine("3. Deposit Cash");
    Console.WriteLine("4. Exit");
    Console.Write("Choose: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.WriteLine($"Current balance: {balance:N2} EGP");
            break;
        case "2":
            Console.WriteLine("Withdraw Cash is not implemented yet.");
            break;
        case "3":
            Console.WriteLine("Deposit Cash is not implemented yet.");
            break;
        case "4":
            running = false;
            break;
        default:
            Console.WriteLine("Invalid choice. Please enter a number from 1 to 4.");
            break;
    }
}
