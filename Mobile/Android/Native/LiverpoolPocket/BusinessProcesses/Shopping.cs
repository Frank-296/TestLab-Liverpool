#nullable disable
using TestLab.Mobile.Android.Native.LiverpoolPocket.Locators;

namespace TestLab.Mobile.Android.Native.LiverpoolPocket.BusinessProcesses;

public class Shopping
{
	public static void SearchProductStep(AndroidDriver driver, List<DataPool> dataPool, ExtentReports report, ExtentTest test)
	{
		TestSteps.SetStepNumber();

		try
		{
			var searchButton = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
				.Until(d => d.FindElement(By.Id(ShoppingLocators.Locators["searchButton_Id"])));

            Assert.That(searchButton.Displayed, Is.True, "The search button is not displayed.");

            searchButton.Click();

            var searchInput = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElement(By.Id(ShoppingLocators.Locators["searchInput_Id"])));

            Assert.That(searchInput.Displayed, Is.True, "The search input is not displayed.");

            searchInput.SendKeys(dataPool.FirstOrDefault(x => x.Parameter == "SearchValue").Value);

            var firstSuggestionOption = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElements(By.XPath(String.Format(ShoppingLocators.Locators["productSuggestions_Xpath"], dataPool
                    .FirstOrDefault(x => x.Parameter == "SearchValue").Value.ToLower()))).FirstOrDefault());

            Assert.That(firstSuggestionOption.Displayed, Is.True, "The suggestions are not displayed.");

            firstSuggestionOption.Click();

            new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElements(By.XPath(String.Format(ShoppingLocators.Locators["productList_Xpath"], dataPool
                    .FirstOrDefault(x => x.Parameter == "SearchValue").Value))).FirstOrDefault());

            TestSteps.StepLogger(driver, test, Status.Pass, "The list of all products related to the search is displayed.", null, true);
        }
		catch (Exception exception)
        {
            ExceptionManager.TestFailureHandler(driver, report, test, "The product search failed.", exception, true);
        }
	}

    public static void SelectProductStep(AndroidDriver driver, List<DataPool> dataPool, ExtentReports report, ExtentTest test)
	{
		TestSteps.SetStepNumber();

		try
        {
            var firstProductOption = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElements(By.XPath(String.Format(ShoppingLocators.Locators["productList_Xpath"], dataPool
                    .FirstOrDefault(x => x.Parameter == "SearchValue").Value))).FirstOrDefault());

            Assert.That(firstProductOption.Displayed, Is.True, "The products are not displayed.");

            firstProductOption.Click();

            var product = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElement(By.Id(ShoppingLocators.Locators["productNameLabel_Id"])));

            Assert.That(product.Displayed, Is.True, "The selected product is not displayed.");
            TestSteps.StepLogger(driver, test, Status.Pass, "The selected product is displayed correctly.", null, true);

            var size = dataPool.FirstOrDefault(x => x.Parameter == "Size")?.Value;

            if (size != null)
            {
                TestSteps.SetStepNumber();

                try
                {
                    driver.FindElement(
                        MobileBy.AndroidUIAutomator(
                            $"new UiScrollable(new UiSelector().scrollable(true))" +
                            $".scrollIntoView(new UiSelector().resourceId(\"{ShoppingLocators.Locators["productAttributesSection_Id"]}\"))"
                        )
                    );

                    new WebDriverWait(driver, TimeSpan.FromSeconds(2)).Until(d => true);

                    var sizeButton = driver.FindElements(By.Id(ShoppingLocators.Locators["sizeButton_Id"]));
                    var sizeOption = driver.FindElements(By.XPath(String.Format(ShoppingLocators.Locators["sizeOption_Xpath"], size)));

                    if (sizeButton.Count != 0)
                    {
                        sizeButton.FirstOrDefault().Click();

                        var sizeListItem = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                            .Until(d => d.FindElement(
                                By.XPath(String.Format(
                                    ShoppingLocators.Locators["sizeListItem_Xpath"], size))
                            ));

                        Assert.That(sizeListItem.Displayed, Is.True, "The size list item is not displayed.");

                        new WebDriverWait(driver, TimeSpan.FromSeconds(2)).Until(d => true);

                        sizeListItem.Click();
                    }
                    else if (sizeOption.Count != 0)
                    {
                        Assert.That(sizeOption.FirstOrDefault().Displayed, Is.True, "The size option is not displayed.");

                        new WebDriverWait(driver, TimeSpan.FromSeconds(2)).Until(d => true);

                        sizeOption.FirstOrDefault().Click();
                    }
                    else
                        Assert.Fail($"No size selector was found for size: {size}");

                    TestSteps.StepLogger(driver, test, Status.Pass, "The size was selected correctly.", null, true);
                }
                catch (Exception exception)
                {
                    ExceptionManager.TestFailureHandler(driver, report, test, "The size selection failed.", exception, true);
                }
            }
		}
		catch (Exception exception)
        {
            ExceptionManager.TestFailureHandler(driver, report, test, "The product selection failed.", exception, true);
        }
    }

    public static void AddProductToShoppingBagStep(AndroidDriver driver, ExtentReports report, ExtentTest test)
    {
        TestSteps.SetStepNumber();

        try
        {
            driver.FindElement(
                MobileBy.AndroidUIAutomator(
                    $"new UiScrollable(new UiSelector().scrollable(true))" +
                    $".scrollIntoView(new UiSelector().resourceId(\"{ShoppingLocators.Locators["addShoppingBagButton_Id"]}\"))"
                )
            );

            driver.FindElement(By.Id(ShoppingLocators.Locators["addShoppingBagButton_Id"])).Click();

            try
            {
                var modal = new WebDriverWait(driver, TimeSpan.FromSeconds(2))
                    .Until(d => d.FindElement(By.XPath(String.Format(ShoppingLocators.Locators["modal_Xpath"], "Protege tu compra"))));

                Assert.That(modal.Displayed, Is.True, "The warranty modal is not displayed.");

                driver.FindElement(
                    MobileBy.AndroidUIAutomator(
                        $"new UiScrollable(new UiSelector().scrollable(true))" +
                        $".scrollIntoView(new UiSelector().resourceId(\"{ShoppingLocators.Locators["declineWarrantyButton_Id"]}\"))"
                    )
                );

                driver.FindElement(By.Id(ShoppingLocators.Locators["declineWarrantyButton_Id"])).Click();

                VerifyAlert(driver, "Agregaste un producto a tu bolsa", test);
            }
            catch (WebDriverTimeoutException)
            {
                VerifyAlert(driver, "Agregaste un producto a tu bolsa", test);
            }
        }
        catch (Exception exception)
        {
            ExceptionManager.TestFailureHandler(driver, report, test, "The product could not be added to the bag.", exception, true);
        }
    }

    private static void VerifyAlert(AndroidDriver driver, String alert, ExtentTest test)
    {
        var topAlert = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
            .Until(d => d.FindElement(By.XPath(String.Format(ShoppingLocators.Locators["topAlert_Xpath"], alert))));

        Assert.That(topAlert.Displayed, Is.True, "The add product to bag alert is not displayed.");
        TestSteps.StepLogger(driver, test, Status.Pass, "The product was added to the bag correctly.", null, true);
    }

    public static void VerifyShoppingBagStep(AndroidDriver driver, ExtentReports report, ExtentTest test)
    {
        TestSteps.SetStepNumber();

        try
        {
            new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElement(By.Id(ShoppingLocators.Locators["shoppingBagButton_Id"]))).Click();

            var headerLabel = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElement(By.XPath(String.Format(ShoppingLocators.Locators["headerLabel_Xpath"], "Mi bolsa"))));

            Assert.That(headerLabel.Displayed, Is.True, "The header label is not displayed.");

            var productsSection = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElement(By.Id(ShoppingLocators.Locators["shoppingBagProductsSection_Id"])));

            Assert.That(productsSection.Displayed, Is.True, "The products section is not displayed.");

            var totalPriceLabel = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElement(By.Id(ShoppingLocators.Locators["shoppingBagAmountLabel_Id"])));

            Assert.That(totalPriceLabel.Displayed, Is.True, "The total price is not displayed.");
            TestSteps.StepLogger(driver, test, Status.Pass, "The total amount to pay is displayed correctly.", null, true);
        }
        catch (Exception exception)
        {
            ExceptionManager.TestFailureHandler(driver, report, test, "The total amount to pay is not shown.", exception, true);
        }
    }
}