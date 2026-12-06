using OpenQA.Selenium;
using SchoolPortal.Selenium.Tests.Infrastructure;

namespace SchoolPortal.Selenium.Tests;

/// <summary>
/// End-to-end tests for registration, login (JWT in sessionStorage) and logout.
/// The app must be running first (Ctrl+F5 in Visual Studio) at TestSettings.BaseUrl.
/// </summary>
public class AuthFlowTests : BrowserTestBase
{
    [Fact]
    public void Register_Student_ThenLogin_ShowsStudentRole()
    {
        // Arrange + Act: register through the form
        var email = RegisterThroughUi("Student", "Selenium Student");

        // Assert: we land on login with the success message
        Assert.Contains("Account created", WaitFor(By.Id("loginInfo")).Text);

        // Act: log in
        LoginThroughUi(email);

        // Assert: top bar shows the Student role
        Assert.Equal("Student", Driver.FindElement(By.Id("navRole")).Text);
        Assert.Equal("Selenium Student", Driver.FindElement(By.Id("navUserName")).Text);
    }

    [Fact]
    public void Register_Teacher_ThenLogin_ShowsTeacherRole()
    {
        var email = RegisterThroughUi("Teacher", "Selenium Teacher");
        LoginThroughUi(email);

        Assert.Equal("Teacher", Driver.FindElement(By.Id("navRole")).Text);
        Assert.True(IsPresent(By.Id("addCourseBtn")), "A Teacher should see the Add course button.");
    }

    [Fact]
    public void Register_WithAnEmailThatAlreadyExists_ShowsError()
    {
        var email = RegisterThroughUi("Student", "First Student");

        // second registration with the same email
        GoTo("/register");
        TypeInto("name", "Second Student");
        SetDate("dob", "2003-01-01");
        TypeInto("regEmail", email);
        TypeInto("regPassword", TestSettings.DefaultPassword);
        TypeInto("confirmPassword", TestSettings.DefaultPassword);
        ClickId("registerBtn");

        Assert.Contains("already exists", WaitFor(By.Id("registerError")).Text);
    }

    [Fact]
    public void Login_StoresJwtInSessionStorage_AndSessionSurvivesRefresh()
    {
        RegisterAndLogin("Student", "Session Student");

        // JWT token-based session: the token is in sessionStorage (not localStorage)
        var session = SessionStorageItem(TestSettings.SessionKey);
        Assert.NotNull(session);
        Assert.Contains("\"token\":\"", session);
        Assert.Null(LocalStorageItem(TestSettings.SessionKey));

        // a JWT has three dot-separated parts: header.payload.signature
        var token = session!.Split("\"token\":\"")[1].Split('"')[0];
        Assert.Equal(3, token.Split('.').Length);

        // refreshing the page keeps the user logged in (sessionStorage survives a refresh)
        Driver.Navigate().Refresh();
        WaitForUrlContaining("/courses");
        Assert.Equal("Student", WaitFor(By.Id("navRole")).Text);
    }

    [Fact]
    public void WithoutAToken_CoursesPage_RedirectsToLogin()
    {
        RegisterAndLogin("Student", "Guard Student");

        // remove the JWT, like closing the tab would
        ClearSessionStorage();
        GoTo("/courses");

        WaitForUrlContaining("/login");
        Assert.True(IsPresent(By.Id("loginBtn")));
    }

    [Fact]
    public void Login_WithWrongPassword_ShowsError_AndStoresNoToken()
    {
        var email = RegisterThroughUi("Student", "Wrong Password Student");

        GoTo("/login");
        TypeInto("email", email);
        TypeInto("password", "not-the-password");
        ClickId("loginBtn");

        Assert.Equal("Invalid email or password.", WaitFor(By.Id("loginError")).Text);
        Assert.Contains("/login", Driver.Url);
        Assert.Null(SessionStorageItem(TestSettings.SessionKey));
    }

    [Fact]
    public void Logout_ClearsTheSession_AndProtectsCoursesPage()
    {
        RegisterAndLogin("Teacher", "Logout Teacher");

        ClickId("logoutBtn");

        WaitForUrlContaining("/login");
        Assert.Null(SessionStorageItem(TestSettings.SessionKey));

        // trying to go back to the courses page after logout is blocked
        GoTo("/courses");
        WaitForUrlContaining("/login");
    }
}
