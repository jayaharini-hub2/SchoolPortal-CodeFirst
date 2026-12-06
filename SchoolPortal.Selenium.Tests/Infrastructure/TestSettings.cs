namespace SchoolPortal.Selenium.Tests.Infrastructure;

/// <summary>
/// Where the app is running and which browser to use.
/// Defaults match the IIS Express profile; override with environment variables if needed:
///   SELENIUM_BASE_URL  (default https://localhost:44390)
///   SELENIUM_BROWSER   chrome | edge   (default chrome)
///   SELENIUM_HEADLESS  true | false    (default false = you can watch the browser)
/// </summary>
public static class TestSettings
{
    public static string BaseUrl =>
        (Environment.GetEnvironmentVariable("SELENIUM_BASE_URL") ?? "https://localhost:44390").TrimEnd('/');

    public static string Browser =>
        (Environment.GetEnvironmentVariable("SELENIUM_BROWSER") ?? "chrome").ToLowerInvariant();

    public static bool Headless =>
        string.Equals(Environment.GetEnvironmentVariable("SELENIUM_HEADLESS"), "true", StringComparison.OrdinalIgnoreCase);

    /// <summary>How long to wait for the React page to show something before failing.</summary>
    public static TimeSpan Timeout => TimeSpan.FromSeconds(10);

    /// <summary>The sessionStorage key the React app uses (see src/auth/tokenStorage.ts).</summary>
    public const string SessionKey = "schoolPortal.auth";

    public const string DefaultPassword = "Secret@123";
}
