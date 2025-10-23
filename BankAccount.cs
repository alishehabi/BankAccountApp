using System;

namespace BankAccountApp
{
    public class BankAccount
    {
        private string accountNumber = "00000";
        private decimal balance = 0;

        // Constructor
        public BankAccount(string accountNumber = "00000", decimal initialBalance = 0)
        {
            this.AccountNumber = accountNumber;
            this.Balance = initialBalance;
        }

        // Property for AccountNumber
        public string AccountNumber
        {
            get { return accountNumber; }
            private set
            {
                if (value.Length != 5)
                {
                    Console.WriteLine("Error: Account number must be exactly 5 digits. Setting default 00000.");
                    accountNumber = "00000";
                }
                else
                {
                    accountNumber = value;
                }
            }
        }

        // Property for Balance
        public decimal Balance
        {
            get { return balance; }
            private set
            {
                if (value < 0)
                {
                    Console.WriteLine("Error: Balance cannot be negative. Setting to £0.");
                    balance = 0;
                }
                else
                {
                    balance = value;
                }
            }
        }

        // Credit method
        public void Credit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Console.WriteLine($"Credited £{amount}. New balance: £{Balance}");
            }
            else
            {
                Console.WriteLine("Amount must be positive.");
            }
        }

        // Debit method
        public void Debit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Amount must be positive.");
            }
            else if (amount > Balance)
            {
                Console.WriteLine("Insufficient funds.");
            }
            else
            {
                Balance -= amount;
                Console.WriteLine($"Debited £{amount}. New balance: £{Balance}");
            }
        }

        // Show balance
        public void ShowBalance()
        {
            Console.WriteLine($"Current balance: £{Balance}");
        }

        public override string ToString()
        {
            return $"BankAccount(AccountNumber: {AccountNumber}, Balance: £{Balance})";
        }

        public void RunApp()
        {
            //var accounts = new Dictionary<string, decimal>
            //{
            //    ["12345"] = 500m,
            //    ["54321"] = 1000m,
            //    ["11111"] = 250m
            //};

            //for (int attempts = 1; attempts <= 3; attempts++)
            //{
            //    Console.Write("Enter your 5-digit account number: ");
            //    string inputAcc = Console.ReadLine();

            //    if (input = variable in dictionary))
            //    {
            //        allow user to enter
            //    }
            //    else
            //    {
            //        Console.WriteLine($"Invalid account number. Attempts left: {3 - attempts}");
            //    }

            //    if (attempts == 3)
            //    {
            //        Console.WriteLine("Too many invalid attempts. Program closing.");
            //        return;
            //    }
            //}

            string choice;
            do
            {
                Console.WriteLine("1 - Check Balance");
                Console.WriteLine("2 - Credit Account");
                Console.WriteLine("3 - Debit Account");
                Console.WriteLine("Q - Quit");
                Console.Write("Choose option: ");
                choice = Console.ReadLine();


                switch (choice)
                {
                    case "1":
                        ShowBalance();
                        break;
                    case "2":
                        Console.Write("Enter amount to credit: ");
                        decimal creditAmount = decimal.Parse(Console.ReadLine());
                        Credit(creditAmount);
                        break;
                    case "3":
                        Console.Write("Enter amount to debit: ");
                        decimal debitAmount = decimal.Parse(Console.ReadLine());
                        Debit(debitAmount);
                        break;
                    case "q":
                    case "Q":
                        Console.WriteLine("Exiting program");
                        break;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            } while (choice != "q" && choice != "Q");
        }
    }
}