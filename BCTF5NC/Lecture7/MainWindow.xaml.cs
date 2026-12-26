using System.Runtime.InteropServices;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Windows.Graphics;

namespace Lecture7
{
    /// <summary>
    /// The application window. Hosts a Frame that shows the sign-in, registration and dashboard pages.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);

            AppWindow.SetIcon("Assets/AppIcon.ico");
            SizeAndCenter(width: 1280, height: 860);

            // Start on the sign-in page.
            RootFrame.Navigate(typeof(MainPage));
        }

        private void RootFrame_Navigated(object sender, NavigationEventArgs e)
        {
            // Signing in or out starts a fresh history: there's nothing to go "back" to.
            if (e.Content is DashboardPage or MainPage)
                RootFrame.BackStack.Clear();

            AppTitleBar.IsBackButtonVisible = RootFrame.CanGoBack;
            AppTitleBar.Subtitle = e.Content switch
            {
                RegisterPage => "Open an account",
                DashboardPage => "My account",
                _ => string.Empty
            };
        }

        private void AppTitleBar_BackRequested(TitleBar sender, object args)
        {
            if (RootFrame.CanGoBack)
                RootFrame.GoBack();
        }

        /// <summary>Sizes the window in effective pixels (DPI-aware), fitted to the screen and centered.</summary>
        private void SizeAndCenter(int width, int height)
        {
            var scale = GetDpiForWindow(WinRT.Interop.WindowNative.GetWindowHandle(this)) / 96.0;
            var area = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Primary).WorkArea;

            var w = Math.Min((int)(width * scale), area.Width - (int)(32 * scale));
            var h = Math.Min((int)(height * scale), area.Height - (int)(32 * scale));
            AppWindow.MoveAndResize(new RectInt32(area.X + (area.Width - w) / 2, area.Y + (area.Height - h) / 2, w, h));

            if (AppWindow.Presenter is OverlappedPresenter presenter)
            {
                presenter.PreferredMinimumWidth = (int)(480 * scale);
                presenter.PreferredMinimumHeight = (int)(520 * scale);
            }
        }

        [DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(IntPtr hwnd);
    }
}
