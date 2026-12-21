using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankLibrary
{
    public enum OperationType
    {
        Deposit,
        Withdrawal,
        TransferIn,
        TransferOut
    }

    public enum Currency
    {
        UAH,
        USD,
        EUR
    }
}
