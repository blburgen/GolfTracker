using Microsoft.Identity.Client;
using Microsoft.Identity.Client.Extensions.Msal;

namespace GolfTracker.Services;

// Manages Microsoft Entra / Personal Microsoft Account authentication and 
// cross-platform MSAL token caching
public class MicrosoftAuthService
{
    private const string ClientId = "6df57443-1a07-469f-a9f3-6674fe35b711";

    // Permissions required to read user profile info and 
    // sync the database file to OneDrive.
    private static readonly string[] Scopes =
    {
        "User.Read",
        "Files.ReadWrite",
        "Files.ReadWrite.AppFolder"
    };

    private static IPublicClientApplication? _app;

    // Lazily builds and returns the singleton MSAL public client 
    // configured with platform-specific redirect URIs.
    private static IPublicClientApplication GetApp()
    {
        if (_app == null)
        {
            var builder = PublicClientApplicationBuilder
                .Create(ClientId)
                .WithAuthority(
                    AzureCloudInstance.AzurePublic,
                    AadAuthorityAudience.AzureAdAndPersonalMicrosoftAccount);

#if ANDROID || IOS
            builder = builder.WithRedirectUri($"msal{ClientId}://auth");
#else
            builder = builder.WithRedirectUri("http://localhost");
#endif

            _app = builder.Build();
        }

        return _app;
    }

    // Ensures persistent token caching is initialized before 
    // returning the shared MSAL client.
    public static async Task<IPublicClientApplication> GetSharedClientAsync()
    {
        await _cacheInitialization.Value;
        return GetApp();
    }

    // Initialize the Windows token cache only once.
    private static readonly Lazy<Task> _cacheInitialization =
        new(InitializeCacheAsync);

    public MicrosoftAuthService()
    {
    }

    // Configures encrypted persistent MSAL token storage on Windows 
    // (iOS and Android handle caching natively).
    private static async Task InitializeCacheAsync()
    {
#if WINDOWS
        var baseDir = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData);

        var cacheDirectory = Path.Combine(
            baseDir, "GolfTracker", "MicrosoftAuth");

        Directory.CreateDirectory(cacheDirectory);

        var storageProperties =
            new StorageCreationPropertiesBuilder(
                "GolfTracker.msalcache.bin",
                cacheDirectory)
            .Build();

        var cacheHelper = await MsalCacheHelper.CreateAsync(
            storageProperties);

        cacheHelper.RegisterCache(GetApp().UserTokenCache);
#endif
    }

    // Attempts silent authentication using a cached account, 
    // falling back to an interactive browser prompt if required.
    public static async Task<AuthenticationResult?> SignInAsync()
    {
        await _cacheInitialization.Value;

        var app = GetApp();
        var accounts = await app.GetAccountsAsync();
        var firstAccount = accounts.FirstOrDefault();

        try
        {
            return await app
                .AcquireTokenSilent(Scopes, firstAccount)
                .ExecuteAsync();
        }
        catch (MsalUiRequiredException)
        {
            // Silent token acquisition failed or no cached account exists;
            // prompt user to sign in interactively.
            var interactiveRequest = app.AcquireTokenInteractive(Scopes);

#if ANDROID
            interactiveRequest = interactiveRequest
                .WithParentActivityOrWindow(Platform.CurrentActivity);
#elif WINDOWS
            interactiveRequest = interactiveRequest
                .WithUseEmbeddedWebView(false);
#endif

            return await interactiveRequest.ExecuteAsync();
        }
    }

    // Check whether an existing Microsoft session can be restored.
    public async Task<bool> IsSignedInAsync()
    {
        await _cacheInitialization.Value;

        var app = GetApp();
        var accounts = await app.GetAccountsAsync();

        if (!accounts.Any())
        {
            return false;
        }

        try
        {
            await app
                .AcquireTokenSilent(Scopes, accounts.First())
                .ExecuteAsync();

            return true;
        }
        catch (MsalUiRequiredException)
        {
            return false;
        }
    }

    // Sign out of GolfTracker by removing cached Microsoft accounts.
    public static async Task SignOutAsync()
    {
        // Ensure the persistent token cache is initialized.
        await _cacheInitialization.Value;

        var app = GetApp();

        // Retrieve all cached Microsoft accounts.
        var accounts = await app.GetAccountsAsync();

        // Remove each account and its cached authentication tokens.
        foreach (var account in accounts)
        {
            await app.RemoveAsync(account);
        }

        // Clear any previously saved account selection.
        Preferences.Default.Remove("MicrosoftAccountId");

        // Return GolfTracker to Guest Mode.
        Preferences.Default.Set("GuestMode", true);
    }
}

