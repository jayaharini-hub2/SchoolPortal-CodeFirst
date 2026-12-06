using OpenQA.Selenium;
using SchoolPortal.Selenium.Tests.Infrastructure;

namespace SchoolPortal.Selenium.Tests;

/// <summary>A Student can read courses but cannot create, edit or delete them - in the UI or via the API.</summary>
public class StudentAccessTests : BrowserTestBase
{
    [Fact]
    public void Student_SeesCourses_ButNoCreateEditOrDeleteButtons()
    {
        RegisterAndLogin("Student", "Readonly Student");
        WaitForCourseList();

        // can READ: the seeded courses are listed
        Assert.NotEmpty(Driver.FindElements(By.CssSelector(".course-row")));

        // cannot CREATE / UPDATE / DELETE: the controls are not rendered at all
        Assert.False(IsPresent(By.Id("addCourseBtn")), "Student must not see Add course.");
        Assert.Empty(Driver.FindElements(By.CssSelector(".edit-btn")));
        Assert.Empty(Driver.FindElements(By.CssSelector(".delete-btn")));
        Assert.Contains("Only teachers can add", WaitFor(By.Id("readOnlyNotice")).Text);
    }

    [Fact]
    public void Student_CallingTheApiDirectly_IsRejectedWith403()
    {
        // Hiding buttons is not security. Even if a student sends the request themselves
        // (from the browser console, Postman...), [Authorize(Roles = "Teacher")] must block it.
        RegisterAndLogin("Student", "Sneaky Student");

        var status = ((IJavaScriptExecutor)Driver).ExecuteAsyncScript(@"
            const done = arguments[arguments.length - 1];
            const session = JSON.parse(sessionStorage.getItem(arguments[0]));
            fetch('/api/courses', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json', 'Authorization': 'Bearer ' + session.token },
                body: JSON.stringify({ code: 'HACK101', title: 'Not allowed', credits: 1 })
            }).then(r => done(r.status)).catch(() => done(-1));", TestSettings.SessionKey);

        Assert.Equal(403L, Convert.ToInt64(status));

        // and nothing was created
        Driver.Navigate().Refresh();
        WaitForCourseList();
        Assert.Empty(Driver.FindElements(By.CssSelector(".course-row[data-code='HACK101']")));
    }
}
