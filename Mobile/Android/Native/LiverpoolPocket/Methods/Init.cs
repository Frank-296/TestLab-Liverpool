#nullable disable
using TestLab.Mobile.Android.Native.LiverpoolPocket.Locators;

namespace TestLab.Mobile.Android.Native.LiverpoolPocket.Methods;

public class Init
{
	public static AndroidDriver LaunchLiverpoolPocketStep(String packageName, String appPackagePath, String deviceSerialNumber)
	{
		try
		{
            var options = new AppiumOptions
            {
                PlatformName = "Android",
                AutomationName = AutomationName.AndroidUIAutomator2,
                App = appPackagePath
            };

            options.AddAdditionalAppiumOption("appium:udid", deviceSerialNumber);
            options.AddAdditionalAppiumOption("appium:appPackage", packageName);
            options.AddAdditionalAppiumOption("appium:appActivity", "mx.com.liverpool.shoppingapp.splash.view.SplashActivity");
            //options.AddAdditionalAppiumOption("appium:appActivity", "mx.com.liverpool.shoppingapp.MainActivity");
            options.AddAdditionalAppiumOption("appium:autoGrantPermissions", true);
            options.AddAdditionalAppiumOption("appium:allowSessionOverride", true);

            var service = AppiumService.Start();
            var driver = new AndroidDriver(service.ServiceUrl, options);

            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

            return driver;
		}
        catch (Exception exception)
        {
            AppiumService.Stop();
            Assert.Fail(exception.Message);

            return null;
        }
    }

    public static void LaunchApplicationValidationStep(AndroidDriver driver, ExtentReports report, ExtentTest test)
    {
        TestSteps.SetStepNumber();

        try
        {
            var permissionQuestion = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElement(By.Id(HomeLocators.Locators["permissionQuestionLabel_Id"])));

            Assert.That(permissionQuestion.Displayed, Is.True, "The permission question is not displayed.");

            driver.FindElement(By.Id(HomeLocators.Locators["denyPermissionButton_Id"])).Click();

            var introLabel = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElement(By.Id(HomeLocators.Locators["introLabel_Id"])));

            Assert.That(introLabel.Displayed, Is.True, "The intro is not displayed.");

            driver.FindElement(By.Id(HomeLocators.Locators["skipIntroButton_Id"])).Click();

            TestSteps.StepLogger(driver, test, Status.Pass, "The application launched successfully.", null, true);
        }
        catch (Exception exception)
        {
            ExceptionManager.TestFailureHandler(driver, report, test, "The application launch failed.", exception, true);
        }
    }
}