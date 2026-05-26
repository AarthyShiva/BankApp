

/*
//[1,2,3,4,5,6,7,8,9

Console.Write("Enter Your Bank Name: ");
string bankName = Console.ReadLine();

bool running = true;

string accountHolderName = "";
string accountNumber = "";

double accountBalanceNumber = 0;

while (running)
{
    // CREATE ACCOUNT DETAILS ONLY FIRST TIME
    if (accountHolderName == "")
    {
        Console.Clear();

        Console.WriteLine("===============================");
        Console.WriteLine(bankName);
        Console.WriteLine("Welcome To Our Bank");
        Console.WriteLine("===============================");
        Console.WriteLine();

        // ACCOUNT HOLDER NAME
        Console.Write("Enter Account Holder Name: ");
        accountHolderName = Console.ReadLine();

        // ACCOUNT NUMBER VALIDATION
        while (true)
        {
            Console.Write("Enter Your Account No: ");

            accountNumber = Console.ReadLine();

            long accNoCheck;

            bool validAccountNumber =
                long.TryParse(accountNumber, out accNoCheck);

            if (validAccountNumber && accNoCheck > 0)
            {
                break;
            }
            else
            {
                Console.WriteLine("Please Enter Valid Account Number.");
            }
        }

        // ACCOUNT BALANCE VALIDATION
        while (true)
        {
            Console.Write("Enter Your Account Balance: ");

            bool validBalance =
                double.TryParse(Console.ReadLine(), out accountBalanceNumber);

            if (validBalance && accountBalanceNumber >= 0)
            {
                break;
            }
            else
            {
                Console.WriteLine("Please Enter Valid Balance.");
            }
        }
    }

    Console.Clear();

    Console.WriteLine("===============================");
    Console.WriteLine(bankName);
    Console.WriteLine("===============================");
    Console.WriteLine();

    Console.WriteLine("1) View Account");
    Console.WriteLine("2) Check Balance");
    Console.WriteLine("3) Deposit");
    Console.WriteLine("4) Withdraw");
    Console.WriteLine("5) Exit");

    Console.Write("\nPlease Enter Your Activity Number: ");

    string userBankInput = Console.ReadLine();

    Console.Clear();

    switch (userBankInput)
    {
        // VIEW ACCOUNT
        case "1":

            Console.WriteLine($"Account Holder: {accountHolderName}");
            Console.WriteLine($"Account Number: {accountNumber}");
            Console.WriteLine($"Account Balance: {accountBalanceNumber:F2}");

            Console.WriteLine("\n===============================\n");

            break;

        // CHECK BALANCE
        case "2":

            Console.WriteLine($"Your Account Balance Is: {accountBalanceNumber:F2}");

            Console.WriteLine("\n===============================\n");

            break;

        // DEPOSIT
        case "3":

            Console.Write("The Amount You Are Planning To Deposit: ");

            double depositAmount;

            bool validDeposit =
                double.TryParse(Console.ReadLine(), out depositAmount);

            if (validDeposit && depositAmount > 0)
            {
                accountBalanceNumber += depositAmount;

                Console.WriteLine("\nDeposit Successful!");
                Console.WriteLine($"Updated Balance: {accountBalanceNumber:F2}");
            }
            else
            {
                Console.WriteLine("\nPlease Enter Valid Deposit Amount.");
            }

            Console.WriteLine("\n===============================\n");

            break;

        // WITHDRAW
        case "4":

            Console.Write("The Amount You Planning To Withdraw: ");

            double withdrawAmount;

            bool validWithdraw =
                double.TryParse(Console.ReadLine(), out withdrawAmount);

            if (validWithdraw && withdrawAmount > 0)
            {
                if (withdrawAmount <= accountBalanceNumber)
                {
                    accountBalanceNumber -= withdrawAmount;

                    Console.WriteLine("\nWithdraw Successful!");
                    Console.WriteLine($"Remaining Balance: {accountBalanceNumber:F2}");
                }
                else
                {
                    Console.WriteLine("\nInsufficient Balance.");
                }
            }
            else
            {
                Console.WriteLine("\nPlease Enter Valid Withdraw Amount.");
            }

            Console.WriteLine("\n===============================\n");

            break;

        // EXIT
        case "5":

            running = false;

            Console.WriteLine("Thank You For Banking With Us");

            break;

        // INVALID MENU
        default:

            Console.WriteLine("Invalid Menu Choice.");

            Console.WriteLine("\n===============================\n");

            break;
    }

    if (running)
    {
        Console.WriteLine("Press Any Key To Return Main Menu...");
        Console.ReadKey();
    }
}


*/









/*

 //[10]

Console.Write("Enter Your Bank Name: ");
string bankName = Console.ReadLine();

Console.Clear();

Console.WriteLine("===============================");
Console.WriteLine(bankName);
Console.WriteLine("Welcome To Our Bank");
Console.WriteLine("===============================");
Console.WriteLine();

// ACCOUNT HOLDER NAME
Console.Write("Enter Account Holder Name: ");
string accountHolderName = Console.ReadLine();

// ACCOUNT NUMBER VALIDATION
string accountNumber;

while (true)
{
    Console.Write("Enter Your Account No: ");

    accountNumber = Console.ReadLine();

    long accCheck;

    bool validAccountNumber =
        long.TryParse(accountNumber, out accCheck);

    if (validAccountNumber && accCheck > 0)
    {
        break;
    }
    else
    {
        Console.WriteLine("Please Enter Valid Account Number.");
    }
}

// ACCOUNT BALANCE VALIDATION
double accountBalanceNumber;

while (true)
{
    Console.Write("Enter Your Account Balance: ");

    bool validBalance =
        double.TryParse(Console.ReadLine(), out accountBalanceNumber);

    if (validBalance && accountBalanceNumber >= 0)
    {
        break;
    }
    else
    {
        Console.WriteLine("Please Enter Valid Balance.");
    }
}

Console.Clear();

Console.WriteLine("===============================");
Console.WriteLine();

ViewAccount(accountHolderName, accountNumber, accountBalanceNumber);

bool running = true;

while (running)
{
    ShowMenu();

    string userBankInput = Console.ReadLine();

    Console.Clear();

    switch (userBankInput)
    {
        // VIEW ACCOUNT
        case "1":

            ViewAccount(accountHolderName, accountNumber, accountBalanceNumber);

            break;

        // CHECK BALANCE
        case "2":

            Console.WriteLine($"Your Account Balance Is: {accountBalanceNumber:F2}");

            PrintLine();

            break;

        // DEPOSIT
        case "3":

            accountBalanceNumber = Deposit(accountBalanceNumber);

            break;

        // WITHDRAW
        case "4":

            accountBalanceNumber = Withdraw(accountBalanceNumber);

            break;

        // EXIT
        case "5":

            running = false;

            Console.WriteLine("Thank You For Banking With Us");

            break;

        // INVALID MENU OPTION
        default:

            Console.WriteLine("Invalid Menu Choice.");

            PrintLine();

            break;
    }

    if (running)
    {
        Console.WriteLine("Press Any Key To Return Main Menu...");
        Console.ReadKey();

        Console.Clear();
    }
}

// VIEW ACCOUNT METHOD
static void ViewAccount(string name, string accNum, double balance)
{
    Console.WriteLine($"Account Holder : {name}");
    Console.WriteLine($"Account Number : {accNum}");
    Console.WriteLine($"Account Balance: {balance:F2}");

    PrintLine();
}

// DEPOSIT METHOD
static double Deposit(double currentBalance)
{
    Console.Write("The Amount You Are Planning To Deposit: ");

    if (double.TryParse(Console.ReadLine(), out double amount) && amount > 0)
    {
        currentBalance += amount;

        Console.WriteLine("Deposit Successful!");
    }
    else
    {
        Console.WriteLine("Invalid Amount.");
    }

    PrintLine();

    return currentBalance;
}

// WITHDRAW METHOD
static double Withdraw(double currentBalance)
{
    Console.Write("The Amount You Are Planning To Withdraw: ");

    if (double.TryParse(Console.ReadLine(), out double amount) && amount > 0)
    {
        if (amount <= currentBalance)
        {
            currentBalance -= amount;

            Console.WriteLine("Withdraw Successful!");
        }
        else
        {
            Console.WriteLine("Insufficient Balance.");
        }
    }
    else
    {
        Console.WriteLine("Invalid Amount.");
    }

    PrintLine();

    return currentBalance;
}

// SHOW MENU METHOD
static void ShowMenu()
{
    Console.WriteLine("1) View Account");
    Console.WriteLine("2) Check Balance");
    Console.WriteLine("3) Deposit");
    Console.WriteLine("4) Withdraw");
    Console.WriteLine("5) Exit");

    Console.Write("\nPlease Enter Your Activity Number: ");
}

// PRINT LINE METHOD
static void PrintLine()
{
    Console.WriteLine("\n===============================\n");
}
 
 
*/
















/*


[11, 12, 13, 14]

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter Your Bank Name: ");
        string bankName = Console.ReadLine();

        Console.Clear();

        Console.WriteLine("==================================");
        Console.WriteLine(bankName);
        Console.WriteLine("Welcome To Our Bank");
        Console.WriteLine("==================================");

        List<BankAccount> accounts = new List<BankAccount>();

        // Create First Account
        CreateAccount(accounts);

        bool run = true;

        while (run)
        {
            Console.WriteLine("========== BANK MENU ==========");
            Console.WriteLine("1. View All Accounts");
            Console.WriteLine("2. Check Balance");
            Console.WriteLine("3. Deposit");
            Console.WriteLine("4. Withdraw");
            Console.WriteLine("5. Transfer");
            Console.WriteLine("6. View Transaction History");
            Console.WriteLine("7. Create New Account");
            Console.WriteLine("8. Exit");
            Console.WriteLine("================================");

            Console.Write("Choose Option: ");
            string choice = Console.ReadLine();

            Console.Clear();

            switch (choice)
            {
                // VIEW ALL ACCOUNTS
                case "1":

                    if (accounts.Count == 0)
                    {
                        Console.WriteLine("No Accounts Found.");
                    }
                    else
                    {
                        foreach (BankAccount account in accounts)
                        {
                            account.ViewBankAccount();
                        }
                    }

                    break;

                // CHECK BALANCE
                case "2":

                    Console.Write("Enter Account Number: ");
                    string balanceAccNo = Console.ReadLine();

                    BankAccount balanceAccount = FindAccount(accounts, balanceAccNo);

                    if (balanceAccount != null)
                    {
                        Console.WriteLine($"\nCurrent Balance: {balanceAccount.GetBalance():C2}");
                    }
                    else
                    {
                        Console.WriteLine("Account Not Found.");
                    }

                    break;

                // DEPOSIT
                case "3":

                    Console.Write("Enter Account Number: ");
                    string depositAccNo = Console.ReadLine();

                    BankAccount depositAccount = FindAccount(accounts, depositAccNo);

                    if (depositAccount != null)
                    {
                        Console.Write("Enter Deposit Amount: ");

                        decimal depositAmount;

                        bool validDeposit = decimal.TryParse(Console.ReadLine(), out depositAmount);

                        if (validDeposit)
                        {
                            depositAccount.Deposit(depositAmount);
                        }
                        else
                        {
                            Console.WriteLine("Invalid Amount.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Account Not Found.");
                    }

                    break;

                // WITHDRAW
                case "4":

                    Console.Write("Enter Account Number: ");
                    string withdrawAccNo = Console.ReadLine();

                    BankAccount withdrawAccount = FindAccount(accounts, withdrawAccNo);

                    if (withdrawAccount != null)
                    {
                        Console.Write("Enter Withdraw Amount: ");

                        decimal withdrawAmount;

                        bool validWithdraw = decimal.TryParse(Console.ReadLine(), out withdrawAmount);

                        if (validWithdraw)
                        {
                            withdrawAccount.Withdraw(withdrawAmount);
                        }
                        else
                        {
                            Console.WriteLine("Invalid Amount.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Account Not Found.");
                    }

                    break;

                // TRANSFER
                case "5":

                    Console.Write("Transfer From Account Number: ");
                    string fromAccNo = Console.ReadLine();

                    BankAccount sender = FindAccount(accounts, fromAccNo);

                    if (sender == null)
                    {
                        Console.WriteLine("Sender Account Not Found.");
                        break;
                    }

                    Console.Write("Transfer To Account Number: ");
                    string toAccNo = Console.ReadLine();

                    BankAccount receiver = FindAccount(accounts, toAccNo);

                    if (receiver == null)
                    {
                        Console.WriteLine("Receiver Account Not Found.");
                        break;
                    }

                    Console.Write("Enter Transfer Amount: ");

                    decimal transferAmount;

                    bool validTransfer = decimal.TryParse(Console.ReadLine(), out transferAmount);

                    if (!validTransfer || transferAmount <= 0)
                    {
                        Console.WriteLine("Invalid Transfer Amount.");
                        break;
                    }

                    bool success = sender.Withdraw(transferAmount);

                    if (success)
                    {
                        receiver.Deposit(transferAmount);

                        sender.AddTransaction($"Transferred {transferAmount:C2} To Account {receiver.GetAccountNumber()}");

                        receiver.AddTransaction($"Received {transferAmount:C2} From Account {sender.GetAccountNumber()}");

                        Console.WriteLine("\nTransfer Successful!");
                    }

                    break;

                // VIEW TRANSACTION HISTORY
                case "6":

                    Console.Write("Enter Account Number: ");
                    string historyAccNo = Console.ReadLine();

                    BankAccount historyAccount = FindAccount(accounts, historyAccNo);

                    if (historyAccount != null)
                    {
                        historyAccount.ViewTransactions();
                    }
                    else
                    {
                        Console.WriteLine("Account Not Found.");
                    }

                    break;

                // CREATE NEW ACCOUNT
                case "7":

                    CreateAccount(accounts);

                    break;

                // EXIT
                case "8":

                    run = false;
                    Console.WriteLine("Thank You For Banking With Us");
                    break;

                default:

                    Console.WriteLine("Invalid Choice");
                    break;
            }

            if (run)
            {
                Console.WriteLine("\nPress Any Key To Continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    // CREATE ACCOUNT METHOD
    static void CreateAccount(List<BankAccount> accounts)
    {
        Console.WriteLine("\n====== CREATE NEW ACCOUNT ======");

        Console.Write("Enter Account Holder Name: ");
        string name = Console.ReadLine();

        string accNo;

        while (true)
        {
            Console.Write("Enter Account Number: ");
            accNo = Console.ReadLine();

            long accCheck;

            bool validAcc = long.TryParse(accNo, out accCheck);

            if (validAcc && accCheck > 0)
            {
                bool exists = false;

                foreach (BankAccount account in accounts)
                {
                    if (account.GetAccountNumber() == accNo)
                    {
                        exists = true;
                        break;
                    }
                }

                if (exists)
                {
                    Console.WriteLine("Account Number Already Exists.");
                }
                else
                {
                    break;
                }
            }
            else
            {
                Console.WriteLine("Invalid Account Number.");
            }
        }

        decimal balance;

        while (true)
        {
            Console.Write("Enter Starting Balance: ");

            bool validBalance = decimal.TryParse(Console.ReadLine(), out balance);

            if (validBalance && balance >= 0)
            {
                break;
            }
            else
            {
                Console.WriteLine("Invalid Balance.");
            }
        }

        BankAccount newAccount = new BankAccount(name, accNo, balance);

        newAccount.AddTransaction($"Account Created With Balance {balance:C2}");

        accounts.Add(newAccount);

        Console.WriteLine("\nAccount Created Successfully!");
    }

    // FIND ACCOUNT METHOD
    static BankAccount FindAccount(List<BankAccount> accounts, string accountNumber)
    {
        foreach (BankAccount account in accounts)
        {
            if (account.GetAccountNumber() == accountNumber)
            {
                return account;
            }
        }

        return null;
    }
}

class BankAccount
{
    private string accountHolderName;
    private string accountNumber;
    private decimal accountBalance;

    // Transaction History List
    private List<string> transactions = new List<string>();

    // CONSTRUCTOR
    public BankAccount(string name, string accNo, decimal balance)
    {
        accountHolderName = name;
        accountNumber = accNo;
        accountBalance = balance;
    }

    // GET ACCOUNT NUMBER
    public string GetAccountNumber()
    {
        return accountNumber;
    }

    // GET BALANCE
    public decimal GetBalance()
    {
        return accountBalance;
    }

    // ADD TRANSACTION
    public void AddTransaction(string message)
    {
        transactions.Add($"{DateTime.Now} - {message}");
    }

    // VIEW TRANSACTION HISTORY
    public void ViewTransactions()
    {
        Console.WriteLine("====== TRANSACTION HISTORY ======");

        if (transactions.Count == 0)
        {
            Console.WriteLine("No Transactions Yet.");
        }
        else
        {
            foreach (string transaction in transactions)
            {
                Console.WriteLine(transaction);
            }
        }

        Console.WriteLine("=================================\n");
    }

    // VIEW ACCOUNT
    public void ViewBankAccount()
    {
        Console.WriteLine("======= ACCOUNT DETAILS =======");
        Console.WriteLine("Account Holder : " + accountHolderName);
        Console.WriteLine("Account Number : " + accountNumber);
        Console.WriteLine($"Balance        : {accountBalance:C2}");
        Console.WriteLine("================================\n");
    }

    // DEPOSIT
    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            accountBalance += amount;

            AddTransaction($"Deposited {amount:C2}");

            Console.WriteLine($"\nDeposit Successful!");
            Console.WriteLine($"Updated Balance: {accountBalance:C2}");
        }
        else
        {
            Console.WriteLine("\nInvalid Deposit Amount.");
        }
    }

    // WITHDRAW
    public bool Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("\nInvalid Withdraw Amount.");
            return false;
        }

        if (amount > accountBalance)
        {
            Console.WriteLine("\nInsufficient Balance.");
            return false;
        }

        accountBalance -= amount;

        AddTransaction($"Withdrawn {amount:C2}");

        Console.WriteLine("\nWithdrawal Successful!");
        Console.WriteLine($"Remaining Balance: {accountBalance:C2}");

        return true;
    }
}

*/