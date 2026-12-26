using Lecture7.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using Windows.System;

namespace Lecture7
{
    /// <summary>
    /// Sign-in page: the client identifies with their personal ID and password.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
            DemoList.ItemsSource = Bank.DemoLogins;
            PersonalIdBox.BeforeTextChanging += Ui.DigitsOnly;
        }

        private void SignIn_Click(object sender, RoutedEventArgs e) => SignIn();

        private void SignIn()
        {
            var id = PersonalIdBox.Text.Trim();

            if (id.Length != Client.PersonalIdLength)
            {
                ShowError($"Enter your {Client.PersonalIdLength}-digit personal ID.");
                PersonalIdBox.Focus(FocusState.Programmatic);
                return;
            }
            if (PasswordInput.Password.Length == 0)
            {
                ShowError("Enter your password.");
                PasswordInput.Focus(FocusState.Programmatic);
                return;
            }

            if (!Bank.TrySignIn(id, PasswordInput.Password))
            {
                ShowError("The personal ID or password is incorrect.");
                // Select the password so typing replaces it (clearing it would hide the error bar).
                PasswordInput.Focus(FocusState.Programmatic);
                PasswordInput.SelectAll();
                return;
            }

            Frame.Navigate(typeof(DashboardPage), null, new DrillInNavigationTransitionInfo());
        }

        private void ShowError(string message) => Ui.ShowInfo(ErrorBar, InfoBarSeverity.Error, "Couldn't sign in", message);

        private void Input_Changed(object sender, RoutedEventArgs e) => Ui.HideInfo(ErrorBar);

        private void PasswordInput_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == VirtualKey.Enter)
            {
                e.Handled = true;
                SignIn();
            }
        }

        private void DemoList_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is DemoLogin demo)
            {
                PersonalIdBox.Text = demo.PersonalId;
                PasswordInput.Password = demo.Password;
                SignInButton.Focus(FocusState.Programmatic);
            }
        }

        private void OpenAccount_Click(object sender, RoutedEventArgs e) =>
            Frame.Navigate(typeof(RegisterPage), null, new SlideNavigationTransitionInfo { Effect = SlideNavigationTransitionEffect.FromRight });
    }
}
