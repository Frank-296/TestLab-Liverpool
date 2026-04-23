using TestLab.Web.Liverpool.Locators;

namespace TestLab.Web.Liverpool.Sections;

public class MenuSection
{
    public static void SelectMenuOptionStep(IWebDriver driver, List<DataPool> dataPool, ExtentReports report, ExtentTest test)
    {
        TestSteps.SetStepNumber();

        try
        {
            var menuButton = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElement(By.XPath(MenuLocators.Locators["menuButton_Xpath"])));

            Assert.That(menuButton.Displayed, Is.True, "The menu button is not displayed.");
            menuButton.Click();

            Thread.Sleep(2000);

            var categoryOption = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElement(By.XPath(string.Format(MenuLocators.Locators["categoryOption_Xpath"], dataPool
                    .FirstOrDefault(x => x.Parameter == "CategoryOption")!.Value))));

            Assert.That(categoryOption.Displayed, Is.True, "The category option is not displayed.");
            var actions = new Actions(driver);
            actions.MoveToElement(categoryOption).Perform();

            var subcategoryOption = driver.FindElement(By.XPath(string.Format(MenuLocators.Locators["subcategoryOption_Xpath"], dataPool
                .FirstOrDefault(x => x.Parameter == "SubcategoryOption")!.Value, dataPool
                .FirstOrDefault(x => x.Parameter == "Product")!.Value)));

            Assert.That(subcategoryOption.Displayed, Is.True, "The subcategory option is not displayed.");
            subcategoryOption.Click();

            TestSteps.StepLogger(driver, test, Status.Pass, "The menu option selection was successful.", null!, true);
        }
        catch (Exception exception)
        {
            ExceptionManager.TestFailureHandler(driver, report, test, "The menu option selection failed.", exception, true);
        }
    }
}