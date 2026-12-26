using System.Collections.ObjectModel;
using System.Numerics;

namespace Lecture7.Models
{
    public sealed record DemoLogin(string FullName, string PersonalId, string Password, string Currency);

    /// <summary>
    /// Keeps every <see cref="Client"/> object in memory and tracks who is signed in.
    /// </summary>
    public static class Bank
    {
        private const string CountryCode = "GE";
        private const string BankCode = "MB"; // fictional "Mini Bank" code

        public static string[] Currencies { get; } = ["GEL", "USD", "EUR"];

        public static ObservableCollection<Client> Clients { get; } = new();

        public static List<DemoLogin> DemoLogins { get; } = new();

        public static Client? CurrentClient { get; private set; }

        static Bank()
        {
            Seed("Giorgi", "Beridze", "01001012345", "1234", "GEL", 1500m);
            Seed("Nino", "Kapanadze", "01024056789", "1234", "GEL", 820.50m);
            Seed("Luka", "Maisuradze", "35001098765", "1234", "USD", 300m);
        }

        public static bool TrySignIn(string personalId, string password)
        {
            var client = Clients.FirstOrDefault(c => c.PersonalId == personalId.Trim());
            if (client is null || !client.CheckPassword(password))
                return false;

            CurrentClient = client;
            return true;
        }

        public static void SignOut() => CurrentClient = null;

        public static Client Register(string firstName, string lastName, string personalId, string password, string currency, decimal openingDeposit)
        {
            if (Clients.Any(c => c.PersonalId == personalId.Trim()))
                throw new InvalidOperationException("A client with this personal ID already exists. Try signing in instead.");

            var account = new Account(GenerateAccountNumber(), currency, openingDeposit);
            var client = new Client(firstName, lastName, personalId, password, account);

            Clients.Add(client);
            CurrentClient = client;
            return client;
        }

        /// <summary>
        /// Builds a 22-character Georgian-style IBAN: GE + 2 check digits + 2-letter bank code + 16 digits.
        /// The check digits are computed with the real IBAN mod-97 algorithm.
        /// </summary>
        public static string GenerateAccountNumber()
        {
            string number;
            do
            {
                var digits = string.Concat(Enumerable.Range(0, 16).Select(_ => Random.Shared.Next(10)));
                var bban = BankCode + digits;
                number = CountryCode + CheckDigits(bban) + bban;
            }
            while (Clients.Any(c => c.Account.Number == number));

            return number;
        }

        private static string CheckDigits(string bban)
        {
            var rearranged = bban + CountryCode + "00";
            var numeric = string.Concat(rearranged.Select(ch => char.IsAsciiLetter(ch) ? (ch - 'A' + 10).ToString() : ch.ToString()));
            var remainder = (int)(BigInteger.Parse(numeric) % 97);
            return (98 - remainder).ToString("00");
        }

        private static void Seed(string first, string last, string personalId, string password, string currency, decimal balance)
        {
            var account = new Account(GenerateAccountNumber(), currency, balance);
            Clients.Add(new Client(first, last, personalId, password, account));
            DemoLogins.Add(new DemoLogin($"{first} {last}", personalId, password, currency));
        }
    }
}
