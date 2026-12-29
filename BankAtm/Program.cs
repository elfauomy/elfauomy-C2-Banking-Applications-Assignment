using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

const string CorrectPin = "1234";
const decimal OpeningBalance = 15000m;
const decimal MinWithdrawal = 100m;
const decimal MaxWithdrawal = 5000m;
const decimal DailyWithdrawalLimit = 10000m;

decimal balance = OpeningBalance;
decimal dailyWithdrawn = 0m;
decimal totalWithdrawn = 0m;
decimal totalDeposited = 0m;

int notes200 = 20;
int notes100 = 30;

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
            Console.Write("Amount to withdraw: ");
            string? amountInput = Console.ReadLine();

            if (!decimal.TryParse(amountInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount)
                || amount <= 0m || amount % 1m != 0m)
            {
                Console.WriteLine("Rejected: invalid amount.");
                break;
            }

            if (amount < MinWithdrawal)
            {
                Console.WriteLine($"Rejected: minimum withdrawal is {MinWithdrawal:N0} EGP.");
                break;
            }

            if (amount > MaxWithdrawal)
            {
                Console.WriteLine($"Rejected: maximum withdrawal per transaction is {MaxWithdrawal:N0} EGP.");
                break;
            }

            if (amount % 100m != 0m)
            {
                Console.WriteLine("Rejected: amount must be a multiple of 100 EGP.");
                break;
            }

            if (amount > balance)
            {
                Console.WriteLine("Rejected: insufficient balance.");
                break;
            }

            decimal remainingDailyLimit = DailyWithdrawalLimit - dailyWithdrawn;
            if (amount > remainingDailyLimit)
            {
                Console.WriteLine($"Rejected: exceeds remaining daily limit ({remainingDailyLimit:N0} EGP).");
                break;
            }

            int requestedAmount = (int)amount;
            int needed200 = requestedAmount / 200;
            if (needed200 > notes200)
            {
                needed200 = notes200;
            }

            int remainderAfter200 = requestedAmount - (needed200 * 200);
            if (remainderAfter200 % 100 != 0)
            {
                Console.WriteLine("Rejected: ATM cannot dispense the exact amount.");
                break;
            }

            int needed100 = remainderAfter200 / 100;
            if (needed100 > notes100)
            {
                Console.WriteLine("Rejected: ATM cannot dispense the exact amount.");
                break;
            }

            notes200 -= needed200;
            notes100 -= needed100;
            balance -= amount;
            dailyWithdrawn += amount;
            totalWithdrawn += amount;

            if (needed200 > 0 && needed100 > 0)
            {
                Console.WriteLine($"Take: {needed200} x 200, {needed100} x 100");
            }
            else if (needed200 > 0)
            {
                Console.WriteLine($"Take: {needed200} x 200");
            }
            else
            {
                Console.WriteLine($"Take: {needed100} x 100");
            }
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
}ر