using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Globalization.NumberFormatting;

namespace Lecture7
{
    /// <summary>Small helpers shared by the pages (also used from x:Bind function bindings).</summary>
    public static class Ui
    {
        public static Brush AmountBrush(bool incoming) =>
            (Brush)Application.Current.Resources[incoming ? "SystemFillColorSuccessBrush" : "TextFillColorPrimaryBrush"];

        /// <summary>Shows money with two decimals and rounds anything finer than a tetri / cent.</summary>
        public static void UseMoneyFormat(NumberBox box)
        {
            box.NumberFormatter = new DecimalFormatter
            {
                IntegerDigits = 1,
                FractionDigits = 2,
                IsGrouped = true,
                NumberRounder = new IncrementNumberRounder
                {
                    Increment = 0.01,
                    RoundingAlgorithm = RoundingAlgorithm.RoundHalfUp
                }
            };
        }

        /// <summary>Reads a positive amount from a NumberBox, or null when it's empty / not positive.</summary>
        public static decimal? ReadAmount(NumberBox box)
        {
            var value = box.Value;
            if (double.IsNaN(value) || value <= 0)
                return null;
            return Math.Round((decimal)value, 2);
        }

        public static void ShowInfo(InfoBar bar, InfoBarSeverity severity, string title, string message)
        {
            bar.Severity = severity;
            bar.Title = title;
            bar.Message = message;
            bar.Visibility = Visibility.Visible;
            bar.IsOpen = true;
        }

        /// <summary>Closes the bar and collapses it, so it doesn't leave an empty gap in a StackPanel.</summary>
        public static void HideInfo(InfoBar bar)
        {
            bar.IsOpen = false;
            bar.Visibility = Visibility.Collapsed;
        }

        /// <summary>Lets only digits into a TextBox (used for the personal ID).</summary>
        public static void DigitsOnly(TextBox sender, TextBoxBeforeTextChangingEventArgs args) =>
            args.Cancel = args.NewText.Any(c => !char.IsAsciiDigit(c));
    }
}
