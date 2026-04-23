using ExtentMedia = AventStack.ExtentReports.Model.Media;

namespace TestLab.Utilities;

public class TestSteps
{
    public static int Step { get; set; } = 0;

    public static HttpStatusCode StepStatusCode { get; set; }

    public static void SetStepNumber() => Step++;

    public static void SetStepStatusCode(HttpStatusCode stepStatusCode) => StepStatusCode = stepStatusCode;

    public static void StepLogger(IWebDriver driver, ExtentTest test, Status status, string message, Exception exception = null!, bool takeScreenshot = true)
    {
        ExtentMedia evidence = default!;
        new WebDriverWait(driver, TimeSpan.FromSeconds(2)).Until(d => true);

        if (takeScreenshot && driver is ITakesScreenshot screenshotDriver)
        {
            var screenshot = screenshotDriver.GetScreenshot();
            evidence = MediaEntityBuilder.CreateScreenCaptureFromBase64String(screenshot.AsBase64EncodedString).Build();
        }

        var step = $"{TestSteps.Step} {message}";

        if (exception is not null)
            step += $"\n{exception.Message}";

        if (evidence is not null)
            test.Log(status, step, evidence);
        else
            test.Log(status, step);
    }

    public static async Task StepLogger(IPage page, ExtentTest test, Status status, string message, Exception exception = null!, bool takeScreenshot = true)
    {
        ExtentMedia evidence = default!;
        await page.WaitForTimeoutAsync(2000);

        if (takeScreenshot)
        {
            var screenshot = await page.ScreenshotAsync();
            evidence = MediaEntityBuilder.CreateScreenCaptureFromBase64String(Convert.ToBase64String(screenshot)).Build();
        }

        var step = $"{TestSteps.Step} {message}";

        if (exception is not null)
            step += $"\n{exception.Message}";

        if (evidence is not null)
            test.Log(status, step, evidence);
        else
            test.Log(status, step);
    }
}