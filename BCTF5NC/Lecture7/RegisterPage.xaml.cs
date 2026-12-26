using Lecture7.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;

namespace Lecture7
{
    /// <summary>
    /// Registration page: creates a new <see cref="Client"/> with a new <see cref="Account"/>.
    /// </summary>
    public sealed partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();

            PersonalIdBox.BeforeTextChanging += Ui.DigitsOnly;
            CurrencyBox.ItemsSource = Bank.Currencies;
            CurrencyBox.SelectedIndex = 0;
            Ui.UseMoneyFormat(OpeningDepositBox);
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            // Quick, friendly checks first; the model classes still validate everything themselves.
            if (string.IsNullOrWhiteSpace(FirstNameBox.Text) || string.IsNullOrWhiteSpace(LastNameBox.Text))
            {
                ShowError("Please enter your first and last name.");
                return;
            }
            if (PersonalIdBox.Text.Length != Client.PersonalIdLength)
            {
                ShowError($"The personal ID must have exactly {Client.PersonalIdLength} digits.");
                PersonalIdBox.Focus(FocusState.Programmatic);
                return;
            }
            if (PasswordInput.Password != ConfirmPasswordInput.Password)
            {
                ShowError("The passwords don't match.");
                ConfirmPasswordInput.Focus(FocusState.Programmatic);
                return;
            }

            var openingDeposit = Ui.ReadAmount(OpeningDepositBox) ?? 0m;
            var currency = (string)CurrencyBox.SelectedItem;

            try
            {
                Bank.Register(FirstNameBox.Text, LastNameBox.Text, PersonalIdBox.Text, PasswordInput.Password, currency, openingDeposit);
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                ShowError(ex.Message);
                return;
            }

            Frame.Navigate(typeof(DashboardPage), null, new DrillInNavigationTransitionInfo());
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
                Frame.GoBack();
            else
                Frame.Navigate(typeof(MainPage));
        }

        private void PersonalId_TextChanged(object sender, TextChangedEventArgs e)
        {
            PersonalIdHint.Text = $"{PersonalIdBox.Text.Length} / {Client.PersonalIdLength} digits";
            Ui.HideInfo(ErrorBar);
        }

        private void CurrencyBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CurrencyBox.SelectedItem is string currency)
                OpeningDepositBox.Header = $"Opening deposit, {currency} (optional)";
        }

        private void Input_Changed(object sender, RoutedEventArgs e) => Ui.HideInfo(ErrorBar);

        private void ShowError(string message)
        {
            Ui.ShowInfo(ErrorBar, InfoBarSeverity.Error, "Please check your details", message);
            ErrorBar.StartBringIntoView(); // the form is long; make sure the message is visible
        }
    }
}
