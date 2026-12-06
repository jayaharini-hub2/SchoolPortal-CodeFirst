using OpenQA.Selenium;
using SchoolPortal.Selenium.Tests.Infrastructure;

namespace SchoolPortal.Selenium.Tests;

/// <summary>A Teacher creates, edits and deletes a course entirely through the browser.</summary>
public class TeacherCrudTests : BrowserTestBase
{
    private static By RowFor(string code) => By.CssSelector($".course-row[data-code='{code}']");

    [Fact]
    public void Teacher_CanCreate_Edit_AndDelete_ACourse()
    {
        // ---------- Arrange: a logged-in Teacher ----------
        RegisterAndLogin("Teacher", "Crud Teacher");
        WaitForCourseList();

        // unique code so the test can run again and again (max 20 chars, the API upper-cases it)
        var code = "SEL" + Random.Shared.Next(100000, 999999);

        // ---------- CREATE ----------
        ClickId("addCourseBtn");
        TypeInto("code", code);
        TypeInto("title", "Selenium Testing Basics");
        TypeInto("credits", "3");
        TypeInto("description", "Created by an automated browser test.");
        ClickId("saveCourseBtn");

        Assert.Equal("Course added.", WaitFor(By.Id("courseSuccess")).Text);
        var row = WaitFor(RowFor(code));
        Assert.Contains("Selenium Testing Basics", row.Text);
        Assert.Contains("Taught by Crud Teacher", row.Text);

        // ---------- READ (after a refresh, the course comes back from the database) ----------
        Driver.Navigate().Refresh();
        WaitForCourseList();
        Assert.True(IsPresent(RowFor(code)), "The new course should still be there after a refresh.");

        // ---------- UPDATE ----------
        WaitFor(RowFor(code)).FindElement(By.CssSelector(".edit-btn")).Click();
        TypeInto("title", "Selenium Testing Advanced");
        TypeInto("credits", "5");
        ClickId("saveCourseBtn");

        Assert.Equal("Course updated.", WaitFor(By.Id("courseSuccess")).Text);
        row = WaitFor(RowFor(code));
        Assert.Contains("Selenium Testing Advanced", row.Text);
        Assert.Contains("5 credits", row.Text);

        // ---------- DELETE (two clicks: Delete, then confirm) ----------
        row.FindElement(By.CssSelector(".delete-btn")).Click();
        WaitFor(RowFor(code)).FindElement(By.CssSelector(".confirm-delete-btn")).Click();

        WaitUntilGone(RowFor(code));
        Assert.Contains("deleted", WaitFor(By.Id("courseSuccess")).Text);
    }

    [Fact]
    public void Teacher_CreatingADuplicateCode_ShowsConflictError()
    {
        RegisterAndLogin("Teacher", "Duplicate Teacher");
        WaitForCourseList();

        // CS101 is created by the seed data in the first migration
        ClickId("addCourseBtn");
        TypeInto("code", "CS101");
        TypeInto("title", "Another intro course");
        ClickId("saveCourseBtn");

        Assert.Contains("already exists", WaitFor(By.Id("courseError")).Text);
        Assert.True(IsPresent(By.Id("courseFormCard")), "The form should stay open so the teacher can fix the code.");
    }
}
