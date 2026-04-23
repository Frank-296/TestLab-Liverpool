namespace TestLab.Utilities;

public static class ExceptionManager
{
    public static void TestFailureHandler(IWebDriver driver, ExtentReports report, ExtentTest test, string message, Exception exception, bool takeScreenshot = true)
    {
        TestSteps.StepLogger(driver, test, Status.Fail, message, exception, takeScreenshot);

        report.Flush();
        driver.Quit();

        if (AppiumService.Service is not null)
            AppiumService.Stop();

        TestSteps.Step = 0;
        Assert.Fail(exception.Message);
    }

    public static async Task TestFailureHandler(IPage page, ExtentReports report, ExtentTest test, string message, Exception exception, bool takeScreenshot = true)
    {
        await TestSteps.StepLogger(page, test, Status.Fail, message, exception, takeScreenshot);

        report.Flush();
        await page.CloseAsync();

        TestSteps.Step = 0;
        Assert.Fail(exception.Message);
    }
}