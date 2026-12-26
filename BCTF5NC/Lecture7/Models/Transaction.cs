namespace Lecture7.Models
{
    public enum TransactionKind
    {
        Opening,
        Deposit,
        Withdrawal,
        TransferIn,
        TransferOut
    }

    /// <summary>
    /// One entry in an account's history. Created by <see cref="Account"/> every time its balance changes.
    /// </summary>
    public sealed class Transaction
    {
        public Transaction(TransactionKind kind, decimal amount, string currency, decimal balanceAfter, string? counterparty = null)
        {
            Kind = kind;
            Amount = amount;
            Currency = currency;
            BalanceAfter = balanceAfter;
            Counterparty = counterparty;
            Timestamp = DateTime.Now;
        }

        public TransactionKind Kind { get; }
        public decimal Amount { get; }
        public string Currency { get; }
        public decimal BalanceAfter { get; }
        public string? Counterparty { get; }
        public DateTime Timestamp { get; }

        public bool IsIncoming => Kind is TransactionKind.Opening or TransactionKind.Deposit or TransactionKind.TransferIn;

        public string Title => Kind switch
        {
            TransactionKind.Opening => "Opening deposit",
            TransactionKind.Deposit => "Deposit",
            TransactionKind.Withdrawal => "Cash withdrawal",
            TransactionKind.TransferIn => $"Transfer from {Counterparty}",
            TransactionKind.TransferOut => $"Transfer to {Counterparty}",
            _ => Kind.ToString()
        };

        public string Subtitle => $"{Timestamp:g}  ·  Balance {BalanceAfter:N2} {Currency}";

        public string AmountText => $"{(IsIncoming ? "+" : "−")}{Amount:N2} {Currency}";

        // Segoe Fluent Icons glyphs
        public string Glyph => Kind switch
        {
            TransactionKind.Opening => "",     // Bank
            TransactionKind.Deposit => "",     // Add
            TransactionKind.Withdrawal => "",  // PaymentCard
            TransactionKind.TransferIn => "",  // Download
            TransactionKind.TransferOut => "", // Send
            _ => ""
        };
    }
}
