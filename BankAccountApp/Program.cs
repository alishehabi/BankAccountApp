using BankAccountApp;

Console.Write("Enter your 5-digit account number: ");
string accNum = Console.ReadLine();

BankAccount account = new BankAccount(accNum, 100);
Console.WriteLine(account.ToString());

account.RunApp();