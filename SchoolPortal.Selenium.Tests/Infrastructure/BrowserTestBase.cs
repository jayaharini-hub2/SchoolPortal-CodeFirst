using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;

namespace SchoolPortal.Selenium.Tests.Infrastructure;

/// <summary>
/// Base class for every Selenium test:
///  - opens a fresh browser before each test (constructor) and closes it after (Dispose),
///    so tests never share a login
///  - offers small helpers (GoTo, TypeInto, Click, WaitFor...) so the tests read like user steps
/// Selenium 4 downloads the matching ChromeDriver / EdgeDriver automatically (Selenium Manager).
/// </summary>
public abstract class BrowserTestBase : IDisposable
{
    protected IWebDriver Driver { get; }
    protected WebDriverWait Wait { get; }

    protected BrowserTestBase()
    {
        Driver = CreateDriver();
        Wait = new WebDriverWait(Driver, TestSettings.Timeout);
        Wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    private static IWebDriver CreateDriver()
    {
        if (TestSettings.Browser == "edge")
        {
            var edge = new EdgeOptions { AcceptInsecureCertificates = true };   // IIS Express dev certificate
            edge.AddArgument("--window-size=1366,900");
            if (TestSettings.Headless) edge.AddArgument("--headless=new");
            return new EdgeDriver(edge);
        }

        var chrome = new ChromeOptions { AcceptInsecureCertificates = true };
        chrome.AddArgument("--window-size=1366,900");
        if (TestSettings.Headless) chrome.AddArgument("--headless=new");
        return new ChromeDriver(chrome);
    }

    public void Dispose()
    {
        Driver.Quit();
        GC.SuppressFinalize(this);
    }

    // ===================== navigation & waiting =====================

    protected void GoTo(string path) => Driver.Navigate().GoToUrl(TestSettings.BaseUrl + path);

    protected void WaitForUrlContaining(string part) =>
        Wait.Until(d => d.Url.Contains(part, StringComparison.OrdinalIgnoreCase));

    protected IWebElement WaitFor(By by) =>
        Wait.Until(d =>
        {
            var element = d.FindElement(by);
            return element.Displayed ? element : null;
        })!;

    protected void WaitUntilGone(By by) =>
        Wait.Until(d => d.FindElements(by).Count == 0);

    protected bool IsPresent(By by) => Driver.FindElements(by).Count > 0;

    // ===================== typing & clicking =====================

    protected void TypeInto(string id, string text)
    {
        var input = WaitFor(By.Id(id));
        input.Clear();
        input.SendKeys(text);
    }

    protected void Click(By by) => WaitFor(by).Click();

    protected void ClickId(string id) => Click(By.Id(id));

    /// <summary>
    /// Sets an &lt;input type="date"&gt; reliably. Typing into date inputs depends on the
    /// PC's date format (dd-mm-yyyy in India, mm/dd/yyyy in the US), so we set the value
    /// with JavaScript and fire the "input" event React listens to.
    /// </summary>
    protected void SetDate(string id, string yyyyMmDd)
    {
        var input = WaitFor(By.Id(id));
        ((IJavaScriptExecutor)Driver).ExecuteScript(@"
            const input = arguments[0];
            const setter = Object.getOwnPropertyDescriptor(HTMLInputElement.prototype, 'value').set;
            setter.call(input, arguments[1]);
            input.dispatchEvent(new Event('input', { bubbles: true }));", input, yyyyMmDd);
    }

    // ===================== browser storage =====================

    protected string? SessionStorageItem(string key) =>
        ((IJavaScriptExecutor)Driver).ExecuteScript("return window.sessionStorage.getItem(arguments[0]);", key) as string;

    protected string? LocalStorageItem(string key) =>
        ((IJavaScriptExecutor)Driver).ExecuteScript("return window.localStorage.getItem(arguments[0]);", key) as string;

    protected void ClearSessionStorage() =>
        ((IJavaScriptExecutor)Driver).ExecuteScript("window.sessionStorage.clear();");

    // ===================== user journeys used by many tests =====================

    /// <summary>Unique email for every run, so tests never collide with old data.</summary>
    protected static string UniqueEmail(string role) =>
        $"{role.ToLowerInvariant()}.{Guid.NewGuid():N}@selenium.test";

    /// <summary>Registers through the UI and returns the email. Ends on the login page.</summary>
    protected string RegisterThroughUi(string role, string name)
    {
        var email = UniqueEmail(role);

        GoTo("/register");
        // the radio input is visually hidden, so click its label (the clickable card)
        Click(By.XPath($"//input[@id='role{role}']/parent::label"));
        TypeInto("name", name);
        SetDate("dob", role == "Teacher" ? "1988-03-21" : "2004-07-09");
        TypeInto("regEmail", email);
        TypeInto("regPassword", TestSettings.DefaultPassword);
        TypeInto("confirmPassword", TestSettings.DefaultPassword);
        ClickId("registerBtn");

        WaitForUrlContaining("/login");
        return email;
    }

    /// <summary>Logs in through the UI and waits for the Courses page.</summary>
    protected void LoginThroughUi(string email, string password = TestSettings.DefaultPassword)
    {
        GoTo("/login");
        TypeInto("email", email);
        TypeInto("password", password);
        ClickId("loginBtn");

        WaitForUrlContaining("/courses");
        WaitFor(By.Id("navRole"));
    }

    /// <summary>Registers a new user of the given role and logs them in.</summary>
    protected string RegisterAndLogin(string role, string name)
    {
        var email = RegisterThroughUi(role, name);
        LoginThroughUi(email);
        return email;
    }

    /// <summary>Waits until the course list has finished loading (at least one row or the empty message).</summary>
    protected void WaitForCourseList() =>
        Wait.Until(d => d.FindElements(By.CssSelector(".course-row")).Count > 0
                     || d.FindElements(By.Id("noCourses")).Count > 0);
}
