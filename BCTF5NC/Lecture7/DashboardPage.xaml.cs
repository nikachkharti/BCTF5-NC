using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using Lecture7.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using Windows.ApplicationModel.DataTransfer;
using Windows.System;

namespace Lecture7
{
    /// <summary>
    /// The signed-in client's dashboard: balance, deposit / withdraw / transfer, history and all clients.
    /// </summary>
    public sealed partial class DashboardPage : Page
    {
        private enum MoneyAction { Deposit, Withdraw, Transfer }

        private MoneyAction _action = MoneyAction.Deposit;

        public DashboardPage()
        {
            Client = Bank.CurrentClient ?? throw new InvalidOperationException("Nobody is signed in.");
            InitializeComponent();

            GreetingText.Text = $"{GreetingForNow()}, {Client.FirstName}";
            Ui.UseMoneyFormat(AmountBox);

            Client.Account.History.CollectionChanged += History_CollectionChanged;
            UpdateEmptyHistory();
            ApplyAction(MoneyAction.Deposit);
        }

        public Client Client { get; }

        public ObservableCollection<Client> Clients => Bank.Clients;

        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            Client.Account.History.CollectionChanged -= History_CollectionChanged;
            base.OnNavigatedFrom(e);
        }

        // ---------- Actions ----------

        private void ActionSelector_SelectionChanged(SelectorBar sender, SelectorBarSelectionChangedEventArgs args)
        {
            var action = sender.SelectedItem == WithdrawTab ? MoneyAction.Withdraw
                       : sender.SelectedItem == TransferTab ? MoneyAction.Transfer
                       : MoneyAction.Deposit;
            ApplyAction(action);
        }

        private void ApplyAction(MoneyAction action)
        {
            _action = action;
            var currency = Client.Account.Currency;

            Ui.HideInfo(ResultBar);
            AmountBox.Header = $"Amount, {currency}";
            AllButton.Visibility = action == MoneyAction.Deposit ? Visibility.Collapsed : Visibility.Visible;
            RecipientPanel.Visibility = action == MoneyAction.Transfer ? Visibility.Visible : Visibility.Collapsed;

            switch (action)
            {
                case MoneyAction.Deposit:
                    ActionDescription.Text = "Top up your balance. The money is available immediately.";
                    break;
                case MoneyAction.Withdraw:
                    ActionDescription.Text = "Withdraw cash from your account. You can't take out more than your balance.";
                    break;
                case MoneyAction.Transfer:
                    ActionDescription.Text = "Send money to another Mini Bank client instantly.";
                    LoadRecipients();
                    break;
            }

            UpdateSubmitButton();
        }

        private void LoadRecipients()
        {
            var selected = RecipientBox.SelectedItem;
            var currency = Client.Account.Currency;
            var recipients = Bank.Clients
                .Where(c => c != Client && c.Account.Currency == currency)
                .ToList();

            RecipientBox.ItemsSource = recipients;
            RecipientBox.SelectedItem = recipients.Contains(selected) ? selected : null;
            RecipientBox.IsEnabled = recipients.Count > 0;

            RecipientNote.Text = recipients.Count > 0
                ? $"Only clients with a {currency} account are listed. Transfers between currencies aren't supported."
                : $"There are no other clients with a {currency} account yet. Open one from the sign-in page to try a transfer.";
        }

        private void Submit_Click(object sender, RoutedEventArgs e) => Submit();

        private void Submit()
        {
            var amount = Ui.ReadAmount(AmountBox);
            if (amount is null)
            {
                ShowResult(InfoBarSeverity.Warning, "Enter an amount", "The amount must be greater than zero.");
                AmountBox.Focus(FocusState.Programmatic);
                return;
            }

            var money = $"{amount:N2} {Client.Account.Currency}";

            try
            {
                switch (_action)
                {
                    case MoneyAction.Deposit:
                        Client.Deposit(amount.Value);
                        ShowResult(InfoBarSeverity.Success, "Deposit complete", $"{money} was added to your balance.");
                        break;

                    case MoneyAction.Withdraw:
                        Client.Withdraw(amount.Value);
                        ShowResult(InfoBarSeverity.Success, "Withdrawal complete", $"Please take your cash: {money}.");
                        break;

                    case MoneyAction.Transfer:
                        if (RecipientBox.SelectedItem is not Client recipient)
                        {
                            ShowResult(InfoBarSeverity.Warning, "Choose a recipient", "Select who should receive the money.");
                            RecipientBox.Focus(FocusState.Programmatic);
                            return;
                        }
                        Client.TransferTo(recipient, amount.Value);
                        ShowResult(InfoBarSeverity.Success, "Transfer sent", $"{money} was sent to {recipient.FullName}.");
                        break;
                }

                AmountBox.Value = double.NaN;
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                ShowResult(InfoBarSeverity.Error, "Operation failed", ex.Message);
            }
        }

        private void ShowResult(InfoBarSeverity severity, string title, string message) =>
            Ui.ShowInfo(ResultBar, severity, title, message);

        private void ResultBar_Closed(InfoBar sender, InfoBarClosedEventArgs args) =>
            sender.Visibility = Visibility.Collapsed;

        private void UpdateSubmitButton()
        {
            var verb = _action switch
            {
                MoneyAction.Withdraw => "Withdraw",
                MoneyAction.Transfer => "Send",
                _ => "Deposit"
            };

            var amount = Ui.ReadAmount(AmountBox);
            SubmitButton.Content = amount is null
                ? verb
                : $"{verb} {amount.Value.ToString("N2", CultureInfo.CurrentCulture)} {Client.Account.Currency}";
        }

        // ---------- Amount input ----------

        private void AmountBox_ValueChanged(NumberBox sender, NumberBoxValueChangedEventArgs args) => UpdateSubmitButton();

        private void AmountBox_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == VirtualKey.Enter)
            {
                e.Handled = true;
                // Commit the typed text to Value before submitting.
                SubmitButton.Focus(FocusState.Programmatic);
                Submit();
            }
        }

        private void QuickAmount_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement { Tag: string tag } && double.TryParse(tag, CultureInfo.InvariantCulture, out var value))
                AmountBox.Value = value;
        }

        private void AllAmount_Click(object sender, RoutedEventArgs e) =>
            AmountBox.Value = (double)Client.Account.Balance;

        private void RecipientBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => Ui.HideInfo(ResultBar);

        // ---------- Misc ----------

        private void History_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => UpdateEmptyHistory();

        private void UpdateEmptyHistory()
        {
            var empty = Client.Account.History.Count == 0;
            EmptyHistory.Visibility = empty ? Visibility.Visible : Visibility.Collapsed;
            HistoryList.Visibility = empty ? Visibility.Collapsed : Visibility.Visible;
        }

        private async void CopyNumber_Click(object sender, RoutedEventArgs e)
        {
            var package = new DataPackage();
            package.SetText(Client.Account.Number);
            Clipboard.SetContent(package);

            CopyIcon.Glyph = ""; // CheckMark
            ToolTipService.SetToolTip(CopyButton, "Copied!");
            await Task.Delay(1500);
            CopyIcon.Glyph = ""; // Copy
            ToolTipService.SetToolTip(CopyButton, "Copy account number");
        }

        private void SignOut_Click(object sender, RoutedEventArgs e)
        {
            Bank.SignOut();
            Frame.Navigate(typeof(MainPage), null, new DrillInNavigationTransitionInfo());
        }

        private static string GreetingForNow() => DateTime.Now.Hour switch
        {
            < 12 => "Good morning",
            < 18 => "Good afternoon",
            _ => "Good evening"
        };
    }
}
