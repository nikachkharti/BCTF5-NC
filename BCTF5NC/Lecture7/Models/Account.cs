using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Lecture7.Models
{
    /// <summary>
    /// A bank account: 22-character account number, 3-letter currency and a balance that can never be negative.
    /// </summary>
    public class Account : INotifyPropertyChanged
    {
        public const int NumberLength = 22;
        public const int CurrencyLength = 3;

        private decimal _balance;

        public Account(string number, string currency, decimal initialBalance = 0)
        {
            Number = ValidateNumber(number);
            Currency = ValidateCurrency(currency);

            if (initialBalance < 0)
                throw new ArgumentOutOfRangeException(nameof(initialBalance), "The opening balance can't be negative.");

            if (initialBalance > 0)
            {
                Balance = initialBalance;
                Record(TransactionKind.Opening, initialBalance);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>Account number, e.g. GE29MB0000000000000001 (exactly 22 characters).</summary>
        public string Number { get; }

        /// <summary>ISO-style currency code, e.g. GEL (exactly 3 letters).</summary>
        public string Currency { get; }

        public decimal Balance
        {
            get => _balance;
            private set
            {
                if (value < 0)
                    throw new InvalidOperationException("The balance can't be negative.");

                _balance = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(BalanceDisplay));
                OnPropertyChanged(nameof(BalanceText));
            }
        }

        /// <summary>Newest first.</summary>
        public ObservableCollection<Transaction> History { get; } = new();

        public string BalanceDisplay => Balance.ToString("N2");
        public string BalanceText => $"{Balance:N2} {Currency}";

        /// <summary>Account number split in groups of 4 for readability.</summary>
        public string FormattedNumber => string.Join(" ", Number.Chunk(4).Select(c => new string(c)));

        public void Deposit(decimal amount)
        {
            EnsurePositive(amount);
            Balance += amount;
            Record(TransactionKind.Deposit, amount);
        }

        public void Withdraw(decimal amount)
        {
            EnsurePositive(amount);
            EnsureFunds(amount);
            Balance -= amount;
            Record(TransactionKind.Withdrawal, amount);
        }

        public void TransferTo(Account target, decimal amount) =>
            TransferTo(target, amount, recipientLabel: target.Number, senderLabel: Number);

        /// <summary>
        /// Moves money to <paramref name="target"/>. Everything is checked before either balance changes,
        /// so a failed transfer leaves both accounts untouched.
        /// </summary>
        internal void TransferTo(Account target, decimal amount, string recipientLabel, string senderLabel)
        {
            ArgumentNullException.ThrowIfNull(target);

            if (ReferenceEquals(target, this))
                throw new InvalidOperationException("You can't transfer money to the same account.");
            if (target.Currency != Currency)
                throw new InvalidOperationException($"Transfers are only possible between accounts in the same currency ({Currency} → {target.Currency}).");

            EnsurePositive(amount);
            EnsureFunds(amount);

            Balance -= amount;
            Record(TransactionKind.TransferOut, amount, recipientLabel);

            target.Balance += amount;
            target.Record(TransactionKind.TransferIn, amount, senderLabel);
        }

        public override string ToString() => $"{Number} — {BalanceText}";

        private void Record(TransactionKind kind, decimal amount, string? counterparty = null) =>
            History.Insert(0, new Transaction(kind, amount, Currency, Balance, counterparty));

        private static void EnsurePositive(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "The amount must be greater than zero.");
        }

        private void EnsureFunds(decimal amount)
        {
            if (amount > Balance)
                throw new InvalidOperationException($"Insufficient funds. Available balance: {BalanceText}.");
        }

        private static string ValidateNumber(string number)
        {
            var normalized = (number ?? string.Empty).Replace(" ", string.Empty).ToUpperInvariant();

            if (normalized.Length != NumberLength)
                throw new ArgumentException($"The account number must be exactly {NumberLength} characters long.", nameof(number));
            if (!normalized.All(char.IsAsciiLetterOrDigit))
                throw new ArgumentException("The account number may contain only Latin letters and digits.", nameof(number));

            return normalized;
        }

        private static string ValidateCurrency(string currency)
        {
            var normalized = (currency ?? string.Empty).Trim().ToUpperInvariant();

            if (normalized.Length != CurrencyLength || !normalized.All(char.IsAsciiLetter))
                throw new ArgumentException($"The currency must be a {CurrencyLength}-letter code, e.g. GEL.", nameof(currency));

            return normalized;
        }

        private void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
