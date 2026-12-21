using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace BankLibrary
{
    internal class Transaction
    {
        [JsonInclude]
        internal Guid Id;
        [JsonInclude]
        internal OperationType Type;
        [JsonInclude]
        internal decimal Amount;
        [JsonInclude]
        internal DateTime Date;
        [JsonInclude]
        internal Guid? SenderAccountId;
        [JsonInclude]
        internal Guid? ReceiverAccountId;
        [JsonInclude]
        internal decimal BalanceAfter;

        [JsonConstructor]
        internal Transaction(
            Guid id,
            OperationType type,
            decimal amount,
            DateTime date,
            Guid? senderAccountId,
            Guid? receiverAccountId,
            decimal balanceAfter)
        {
            Id = id;
            Type = type;
            Amount = amount;
            Date = date;
            SenderAccountId = senderAccountId;
            ReceiverAccountId = receiverAccountId;
            BalanceAfter = balanceAfter;
        }

        internal Transaction(
            OperationType type,
            decimal amount,
            Guid? senderAccountId,
            Guid? receiverAccountId,
            decimal balanceAfter)
        {
            Id = Guid.NewGuid();
            Type = type;
            Amount = amount;
            Date = DateTime.Now;
            SenderAccountId = senderAccountId;
            ReceiverAccountId = receiverAccountId;
            BalanceAfter = balanceAfter;
        }

        public override string ToString()
        {
            string info = $"[{Date:dd.MM.yyyy HH:mm:ss}] {Type}: " +
                $"{Amount} (Баланс пiсля: {BalanceAfter})";
            if (SenderAccountId.HasValue && ReceiverAccountId.HasValue)
            {
                info += $" | Вiд: {SenderAccountId} -> Кому: {ReceiverAccountId}";
            }
            return info;
        }
    }
}
