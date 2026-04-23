#nullable disable
using TestLab.Mobile.Android.Native.LiverpoolPocket.Locators;

namespace TestLab.Mobile.Android.Native.LiverpoolPocket.Sections;

public class MenuSection
{
    public static void SelectMenuOptionStep(AndroidDriver driver, List<DataPool> dataPool, ExtentReports report, ExtentTest test)
    {
        TestSteps.SetStepNumber();

        try
        {
            var bottomMenu = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElement(By.Id(MenuLocators.Locators["bottomMenu_Id"])));

            Assert.That(bottomMenu.Displayed, Is.True, "The bottom menu is not displayed.");

            var menuOption = driver.FindElement(By.XPath(String.Format(MenuLocators.Locators["menuOption_Xpath"], dataPool
                .FirstOrDefault(x => x.Parameter == "MenuOption").Value)));

            Assert.That(menuOption.Displayed, Is.True, "The menu option is not displayed.");

            menuOption.Click();

            TestSteps.StepLogger(driver, test, Status.Pass, "The menu option selection was successful.", null, true);
        }
        catch (Exception exception)
        {
            ExceptionManager.TestFailureHandler(driver, report, test, "The menu option selection failed.", exception, true);
        }
    }
}