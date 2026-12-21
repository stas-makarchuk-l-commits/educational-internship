using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace BankLibrary
{
    public class BankAccount
    {
        [JsonInclude]
        internal Guid Id;
        [JsonInclude]
        internal decimal Balance;
        [JsonInclude]
        internal Currency Currency;
        [JsonInclude]
        internal List<Transaction> Transactions;

        [JsonConstructor]
        internal BankAccount(
            Guid id, 
            decimal balance, 
            Currency currency, 
            List<Transaction> transactions)
        {
            Id = id;
            Balance = balance;
            Currency = currency;
            Transactions = transactions ?? new List<Transaction>();
        }

        internal BankAccount(Currency currency, decimal initialBalance = 0)
        {
            if (initialBalance < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(initialBalance),
                    "Початковий баланс не може бути вiд'ємним.");
            }

            Id = Guid.NewGuid();
            Balance = initialBalance;
            Currency = currency;
            Transactions = new List<Transaction>();

            if (initialBalance > 0)
            {
                Transactions.Add(new Transaction(
                    OperationType.Deposit,
                    initialBalance,
                    null,
                    Id,
                    Balance
                ));
            }
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(amount),
                    "Сума поповнення рахунку повинна бути додатною.");
            }

            Balance += amount;

            Transactions.Add(new Transaction(
                OperationType.Deposit,
                amount,
                null,
                Id,
                Balance
            ));
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(amount),
                    "Сума зняття коштiв з рахунку повинна бути додатною.");
            }
            if (amount > Balance)
            {
                throw new InvalidOperationException(
                    "Недостатньо коштiв на рахунку.");
            }

            Balance -= amount;

            Transactions.Add(new Transaction(
                OperationType.Withdrawal,
                amount,
                Id,
                null,
                Balance
            ));
        }

        public void Transfer(BankAccount receiver, decimal amount)
        {
            if (receiver == null)
            {
                throw new ArgumentNullException(
                    nameof(receiver),
                    "Рахунок отримувача не може бути null.");
            }

            if (receiver == this)
            {
                throw new InvalidOperationException(
                    "Неможливо переказати кошти на той самий рахунок.");
            }

            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(amount),
                    "Сума переказу повинна бути додатною.");
            }

            if (amount > Balance)
            {
                throw new InvalidOperationException(
                    "Недостатньо коштiв на рахунку.");
            }

            if (Currency != receiver.Currency)
            {
                throw new InvalidOperationException(
                    "Валюти рахункiв не збiгаються.");
            }

            Balance -= amount;
            receiver.Balance += amount;

            Guid transactionId = Guid.NewGuid();
            DateTime transactionDate = DateTime.Now;

            Transactions.Add(new Transaction(
                transactionId,
                OperationType.TransferOut,
                amount,
                transactionDate,
                Id,
                receiver.Id,
                Balance
            ));

            receiver.Transactions.Add(new Transaction(
                transactionId,
                OperationType.TransferIn,
                amount,
                transactionDate,
                Id,
                receiver.Id,
                receiver.Balance
            ));
        }

        public void ShowRecentTransactions(int count)
        {
            if (count <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(count),
                    "Кiлькiсть транзакцiй має бути бiльшою за 0.");
            }

            if (Transactions.Count == 0)
            {
                Console.WriteLine("Iсторiя транзакцiй порожня.");
                return;
            }

            int startIndex = Math.Max(0, Transactions.Count - count);

            for (int i = Transactions.Count - 1; i >= startIndex; i--)
            {
                Console.WriteLine(Transactions[i].ToString());
                Console.WriteLine("-----------------------------");
            }
        }

        public void ShowReport(DateTime from, DateTime to)
        {
            if (from > to)
            {
                throw new ArgumentException("Початкова дата не може бути пiзнiшою за кiнцеву.");
            }

            int totalCount = 0;
            int depositsCount = 0;
            int withdrawalsCount = 0;
            int transfersInCount = 0;
            int transfersOutCount = 0;

            decimal totalIncome = 0;
            decimal totalExpense = 0;

            foreach (var t in Transactions)
            {
                if (t.Date >= from && t.Date <= to)
                {
                    totalCount++;

                    if (t.Type == OperationType.Deposit)
                    {
                        depositsCount++;
                        totalIncome += t.Amount;
                    }
                    else if (t.Type == OperationType.Withdrawal)
                    {
                        withdrawalsCount++;
                        totalExpense += t.Amount;
                    }
                    else if (t.Type == OperationType.TransferIn)
                    {
                        transfersInCount++;
                        totalIncome += t.Amount;
                    }
                    else if (t.Type == OperationType.TransferOut)
                    {
                        transfersOutCount++;
                        totalExpense += t.Amount;
                    }
                }
            }

            decimal netChange = totalIncome - totalExpense;

            Console.WriteLine($"=== ЗВIТ ПО РАХУНКУ {Id} ===");
            Console.WriteLine($"Поточний баланс: {Balance} {Currency}");
            Console.WriteLine($"Всього операцiй за перiод: {totalCount}");
            Console.WriteLine($" - Поповнень: {depositsCount}");
            Console.WriteLine($" - Зняття коштiв: {withdrawalsCount}");
            Console.WriteLine($" - Вхiдних переказiв: {transfersInCount}");
            Console.WriteLine($" - Вихiдних переказiв: {transfersOutCount}");
            Console.WriteLine($"Сума надходжень: {totalIncome} {Currency}");
            Console.WriteLine($"Сума витрат: {totalExpense} {Currency}");
            Console.WriteLine($"Загальна змiна балансу за перiод: {netChange} {Currency}");
        }
    }
}

