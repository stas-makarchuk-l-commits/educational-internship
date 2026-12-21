using BankLibrary;

namespace v3_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            string filePath = "bank_data.json";
            Bank restoredBank = new Bank();
            restoredBank.LoadFromFile(filePath);

            foreach (var acc in restoredBank.Accounts)
            {
                acc.ShowReport(DateTime.Now.AddDays(-1), DateTime.Now.AddDays(1));
                acc.ShowRecentTransactions(5);
                Console.WriteLine();
            }

            if (restoredBank.Accounts.Count > 0)
            {
                restoredBank.Accounts[0].Deposit(100);
                restoredBank.Accounts[0].ShowReport(
                    DateTime.Now.AddDays(-1), DateTime.Now.AddDays(1));
                restoredBank.SaveToFile(filePath);
            }





            //Bank bank = new Bank();

            //BankAccount uahAccount1 = bank.CreateAccount(Currency.UAH, 1000);
            //BankAccount uahAccount2 = bank.CreateAccount(Currency.UAH, 500);
            //BankAccount usdAccount = bank.CreateAccount(Currency.USD, 100);

            //uahAccount1.Deposit(500);
            //uahAccount1.Withdraw(200);
            //uahAccount1.Transfer(uahAccount2, 300);

            //try
            //{
            //    uahAccount1.Withdraw(50000);
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.Message);
            //}

            //try
            //{
            //    uahAccount1.Transfer(usdAccount, 100);
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.Message);
            //}

            //Console.WriteLine();
            //uahAccount1.ShowRecentTransactions(4);

            //Console.WriteLine();
            //uahAccount1.ShowReport(DateTime.Now.AddDays(-1), DateTime.Now.AddDays(1));

            //Console.WriteLine();
            //uahAccount2.ShowReport(DateTime.Now.AddDays(-1), DateTime.Now.AddDays(1));

            //bank.SaveToFile(filePath);
        }
    }
}
