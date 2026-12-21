using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;
using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("System.Text.Json")]

namespace BankLibrary
{
    public class Bank
    {
        private List<BankAccount> _accounts;
        public IReadOnlyList<BankAccount> Accounts => _accounts.AsReadOnly();
        public Bank()
        {
            _accounts = new List<BankAccount>();
        }

        public BankAccount CreateAccount(Currency currency, decimal initialBalance = 0)
        {
            BankAccount newAccount = new BankAccount(currency, initialBalance);
            _accounts.Add(newAccount);
            return newAccount;
        }

        public void SaveToFile(string filePath)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(_accounts, options);
            File.WriteAllText(filePath, json);
        }

        public void LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                _accounts = new List<BankAccount>();
                return;
            }

            string json = File.ReadAllText(filePath);
            var loadedAccounts = JsonSerializer.Deserialize<List<BankAccount>>(json);

            if (loadedAccounts != null)
            {
                _accounts = loadedAccounts;
            }
            else
            {
                _accounts = new List<BankAccount>();
            }
        }
    }
}