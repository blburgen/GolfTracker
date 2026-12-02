
using GolfTracker.Services;

namespace GolfTracker.Controls;

public partial class NavigationHeader : ContentView
{
    private const double DesktopBreakpoint = 800;

    private static readonly Color HoverColor =
        Color.FromArgb("#86EFAC");

    // Prevent multiple sign-out requests.
    private bool _isSigningOut = false;

    public NavigationHeader()
    {
        InitializeComponent();

        Loaded += OnHeaderLoaded;
        Unloaded += OnHeaderUnloaded;
    }

    // Set up active navigation when the header appears.
    private void OnHeaderLoaded(object? sender, EventArgs e)
    {
        if (Shell.Current is not null)
        {
            Shell.Current.Navigated -= OnShellNavigated;
            Shell.Current.Navigated += OnShellNavigated;
        }

        UpdateActiveNavigation();
    }

    // Clean up when the header is removed.
    private void OnHeaderUnloaded(object? sender, EventArgs e)
    {
        if (Shell.Current is not null)
        {
            Shell.Current.Navigated -= OnShellNavigated;
        }
    }

    // Update whenever Shell finishes navigating.
    private void OnShellNavigated(
        object? sender,
        ShellNavigatedEventArgs e)
    {
        UpdateActiveNavigation();
    }

    // Update the authentication navigation link.
    private void UpdateAuthenticationNavigation()
    {
        bool isGuest = Preferences.Default.Get("GuestMode", true);

        SignInDesktop.Text = isGuest ? "Sign In" : "Sign Out";
        SignInMobile.Text = isGuest ? "Sign In" : "Sign Out";
    }

    // Highlight the current page.
    private void UpdateActiveNavigation()
    {
        UpdateAuthenticationNavigation();

        if (Shell.Current?.CurrentState?.Location is null)
            return;

        bool isGuest = Preferences.Default.Get("GuestMode", true);

        string currentRoute = Shell.Current.CurrentState.Location
            .ToString()
            .Split('?', '#')[0]
            .TrimEnd('/')
            .Split('/')
            .LastOrDefault() ?? "";

        // Desktop: underline the active page.
        WelcomeUnderline.IsVisible =
            currentRoute == "WelcomePage";

        SignInUnderline.IsVisible =
            isGuest && currentRoute == "SignIn";

        NewGameUnderline.IsVisible =
            currentRoute == "NewGame";

        HistoryUnderline.IsVisible =
            currentRoute == "History";

        // Mobile: green text on the active page.
        WelcomeMobile.TextColor =
            currentRoute == "WelcomePage"
                ? HoverColor : Colors.White;

        SignInMobile.TextColor =
            isGuest && currentRoute == "SignIn"
                ? HoverColor : Colors.White;

        NewGameMobile.TextColor =
            currentRoute == "NewGame"
                ? HoverColor : Colors.White;

        HistoryMobile.TextColor =
            currentRoute == "History"
                ? HoverColor : Colors.White;
    }

    // Responsive desktop/mobile navigation.
    private void Header_SizeChanged(object? sender, EventArgs e)
    {
        bool isDesktop = Width >= DesktopBreakpoint;

        DesktopNavigation.IsVisible = isDesktop;
        MobileMenuButton.IsVisible = !isDesktop;

        if (isDesktop)
        {
            MobileMenu.IsVisible = false;
        }
    }

    // Toggle mobile menu.
    private void OnMenuClicked(object? sender, EventArgs e)
    {
        UpdateAuthenticationNavigation();

        MobileMenu.IsVisible = !MobileMenu.IsVisible;
    }

    // Navigate when a link is tapped.
    private async void OnNavigateTapped(
        object? sender,
        TappedEventArgs e)
    {
        if (_isSigningOut)
            return;

        if (e.Parameter is not string route)
            return;

        MobileMenu.IsVisible = false;

        bool isGuest = Preferences.Default.Get("GuestMode", true);

        // If authenticated, the Sign In link becomes Sign Out.
        if (route == "SignIn" && !isGuest)
        {
            await SignOutAsync();
            return;
        }

        await Shell.Current.GoToAsync($"//{route}");
    }

    // Confirm and sign out of GolfTracker.
    private async Task SignOutAsync()
    {
        if (_isSigningOut)
            return;

        _isSigningOut = true;

        try
        {
            bool confirmed = await Shell.Current.DisplayAlertAsync(
                "Sign Out",
                "Are you sure you want to sign out of GolfTracker?",
                "Sign Out",
                "Cancel");

            if (!confirmed)
                return;

            // Prevent pending restoration from overriding sign-out.
            if (Shell.Current is AppShell appShell)
            {
                appShell.CancelPendingSessionRestore();
            }

            // Remove cached Microsoft authentication tokens.
            await MicrosoftAuthService.SignOutAsync();

            // Ensure GolfTracker is in Guest Mode.
            Preferences.Default.Set("GuestMode", true);

            // Refresh the navigation links.
            UpdateActiveNavigation();

            // Return the user to the Sign In page.
            await Shell.Current.GoToAsync("//SignIn");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync(
                "Sign Out Error",
                ex.Message,
                "OK");
        }
        finally
        {
            _isSigningOut = false;
        }
    }

    // Welcome hover.
    private void OnWelcomeHover(object? sender, PointerEventArgs e)
    {
        WelcomeDesktop.TextColor = HoverColor;
    }

    private void OnWelcomeExit(object? sender, PointerEventArgs e)
    {
        WelcomeDesktop.TextColor = Colors.White;
    }

    // Sign In / Sign Out hover.
    private void OnSignInHover(object? sender, PointerEventArgs e)
    {
        SignInDesktop.TextColor = HoverColor;
    }

    private void OnSignInExit(object? sender, PointerEventArgs e)
    {
        SignInDesktop.TextColor = Colors.White;
    }

    // New Game hover.
    private void OnNewGameHover(object? sender, PointerEventArgs e)
    {
        NewGameDesktop.TextColor = HoverColor;
    }

    private void OnNewGameExit(object? sender, PointerEventArgs e)
    {
        NewGameDesktop.TextColor = Colors.White;
    }

    // History hover.
    private void OnHistoryHover(object? sender, PointerEventArgs e)
    {
        HistoryDesktop.TextColor = HoverColor;
    }

    private void OnHistoryExit(object? sender, PointerEventArgs e)
    {
        HistoryDesktop.TextColor = Colors.White;
    }
}

