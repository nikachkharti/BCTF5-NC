namespace Lecture7.Models
{
    /// <summary>
    /// A bank client: first name, last name, 11-digit personal ID, password and an account.
    /// </summary>
    public class Client
    {
        public const int PersonalIdLength = 11;
        public const int MinPasswordLength = 4;

        // The password is never exposed; it can only be checked.
        private readonly string _password;

        public Client(string firstName, string lastName, string personalId, string password, Account account)
        {
            FirstName = ValidateName(firstName, "First name");
            LastName = ValidateName(lastName, "Last name");
            PersonalId = ValidatePersonalId(personalId);
            _password = ValidatePassword(password);
            Account = account ?? throw new ArgumentNullException(nameof(account));
        }

        public string FirstName { get; }
        public string LastName { get; }
        public string PersonalId { get; }
        public Account Account { get; }

        public string FullName => $"{FirstName} {LastName}";

        /// <summary>Only the last 4 digits are shown, e.g. •••••••2345.</summary>
        public string MaskedPersonalId => new string('•', PersonalIdLength - 4) + PersonalId[^4..];

        public bool CheckPassword(string password) => _password == password;

        public void Deposit(decimal amount) => Account.Deposit(amount);

        public void Withdraw(decimal amount) => Account.Withdraw(amount);

        public void TransferTo(Client recipient, decimal amount)
        {
            ArgumentNullException.ThrowIfNull(recipient);
            Account.TransferTo(recipient.Account, amount, recipientLabel: recipient.FullName, senderLabel: FullName);
        }

        public override string ToString() => $"{FullName} ({PersonalId}) — {Account}";

        private static string ValidateName(string value, string field)
        {
            var name = (value ?? string.Empty).Trim();

            if (name.Length == 0)
                throw new ArgumentException($"{field} is required.");
            if (!name.All(c => char.IsLetter(c) || c is '-' or ' ' or '\''))
                throw new ArgumentException($"{field} may contain only letters.");

            return name;
        }

        private static string ValidatePersonalId(string value)
        {
            var id = (value ?? string.Empty).Trim();

            if (id.Length != PersonalIdLength || !id.All(char.IsAsciiDigit))
                throw new ArgumentException($"The personal ID must consist of exactly {PersonalIdLength} digits.");

            return id;
        }

        private static string ValidatePassword(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length < MinPasswordLength)
                throw new ArgumentException($"The password must be at least {MinPasswordLength} characters long.");

            return value;
        }
    }
}
