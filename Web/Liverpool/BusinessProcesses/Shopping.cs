using TestLab.Web.Liverpool.Locators;

namespace TestLab.Web.Liverpool.BusinessProcesses;

public class Shopping
{
    public static void SearchProductStep(IWebDriver driver, List<DataPool> dataPool, ExtentReports report, ExtentTest test)
    {
        TestSteps.SetStepNumber();

        try
        {
            var searchInput = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElement(By.XPath(ShoppingLocators.Locators["searchInput_Xpath"])));

            Assert.That(searchInput.Displayed, Is.True, "The search input is not displayed.");

            searchInput.SendKeys(dataPool.FirstOrDefault(x => x.Parameter == "SearchValue")!.Value);

            var firstSuggestionOption = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElements(By.XPath(string.Format(ShoppingLocators.Locators["productSuggestions_Xpath"], dataPool
                    .FirstOrDefault(x => x.Parameter == "SearchValue")!.Value.ToLower()))).FirstOrDefault());

            Assert.That(firstSuggestionOption.Displayed, Is.True, "The suggestions are not displayed.");

            firstSuggestionOption.Click();

            new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElements(By.XPath(string.Format(ShoppingLocators.Locators["productList_Xpath"], dataPool
                    .FirstOrDefault(x => x.Parameter == "SearchValue")!.Value))).FirstOrDefault());

            TestSteps.StepLogger(driver, test, Status.Pass, "The list of all products related to the search is displayed.", null!, true);
        }
        catch (Exception exception)
        {
            ExceptionManager.TestFailureHandler(driver, report, test, "The product search failed.", exception, true);
        }
    }

    public static void SelectProductStep(IWebDriver driver, List<DataPool> dataPool, ExtentReports report, ExtentTest test)
    {
        TestSteps.SetStepNumber();

        try
        {
            var firstProductOption = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElements(By.XPath(string.Format(ShoppingLocators.Locators["productList_Xpath"], dataPool
                    .FirstOrDefault(x => x.Parameter == "SearchValue")!.Value))).FirstOrDefault());

            Assert.That(firstProductOption.Displayed, Is.True, "The products are not displayed.");

            firstProductOption.Click();

            var product = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElement(By.XPath(ShoppingLocators.Locators["productNameLabel_Xpath"])));

            Assert.That(product.Displayed, Is.True, "The selected product is not displayed.");
            TestSteps.StepLogger(driver, test, Status.Pass, "The selected product is displayed correctly.", null!, true);

            var size = dataPool.FirstOrDefault(x => x.Parameter == "Size")?.Value;

            if (size != null)
            {
                TestSteps.SetStepNumber();

                try
                {
                    var sizeButton = driver.FindElement(By.XPath(ShoppingLocators.Locators["productSizeAttribute_Xpath"]));
                    //((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", sizeButton);

                    //sizeButton.Click();

                    new WebDriverWait(driver, TimeSpan.FromSeconds(2)).Until(d => true);

                    var sizeOption = driver.FindElements(By.XPath(string.Format(ShoppingLocators.Locators["sizeOption_Xpath"], size)));
                    
                    if (sizeOption.Count != 0)
                    {
                        Assert.That(sizeOption.FirstOrDefault()!.Displayed, Is.True, "The size option is not displayed.");
                        new WebDriverWait(driver, TimeSpan.FromSeconds(2)).Until(d => true);
                        sizeOption.FirstOrDefault()!.Click();
                    }
                    else
                        Assert.Fail($"No size selector was found for size: {size}");

                    //var sizeListItem = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                    //    .Until(d => d.FindElement(
                    //        By.XPath(string.Format(
                    //            ShoppingLocators.Locators["sizeListItem_Xpath"], size))
                    //    ));

                    //Assert.That(sizeListItem.Displayed, Is.True, "The size list item is not displayed.");

                    //new WebDriverWait(driver, TimeSpan.FromSeconds(2)).Until(d => true);

                    //sizeListItem.Click();

                    TestSteps.StepLogger(driver, test, Status.Pass, "The size was selected correctly.", null!, true);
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

    public static void AddProductToShoppingBagStep(IWebDriver driver, ExtentReports report, ExtentTest test)
    {
        TestSteps.SetStepNumber();

        try
        {
            Thread.Sleep(2000);

            var addShoppingBagButton = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElement(By.Id(ShoppingLocators.Locators["addShoppingBagButton_Id"])));

            //((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", addShoppingBagButton);

            addShoppingBagButton.Click();

            try
            {
                var modal = new WebDriverWait(driver, TimeSpan.FromSeconds(2))
                    .Until(d => d.FindElement(By.XPath(string.Format(ShoppingLocators.Locators["modal_Xpath"], "Protege tu compra"))));

                Assert.That(modal.Displayed, Is.True, "The warranty modal is not displayed.");

                driver.FindElement(By.XPath(ShoppingLocators.Locators["declineWarrantyButton_Xpath"])).Click();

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

    private static void VerifyAlert(IWebDriver driver, string alert, ExtentTest test)
    {
        var topAlert = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
            .Until(d => d.FindElement(By.XPath(string.Format(ShoppingLocators.Locators["topAlert_Xpath"], alert))));

        Assert.That(topAlert.Displayed, Is.True, "The add product to bag alert is not displayed.");
        TestSteps.StepLogger(driver, test, Status.Pass, "The product was added to the bag correctly.", null!, true);
    }

    public static void VerifyShoppingBagStep(IWebDriver driver, ExtentReports report, ExtentTest test)
    {
        TestSteps.SetStepNumber();

        try
        {
            var shoppingBagButton = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElement(By.XPath(ShoppingLocators.Locators["shoppingBagButton_Xpath"])));

            //((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", shoppingBagButton);

            Thread.Sleep(2000);

            shoppingBagButton.Click();

            var headerLabel = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElement(By.XPath(string.Format(ShoppingLocators.Locators["headerLabel_Xpath"], "Mi bolsa"))));

            Assert.That(headerLabel.Displayed, Is.True, "The header label is not displayed.");

            var productsSection = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElement(By.XPath(ShoppingLocators.Locators["shoppingBagProductList_Xpath"])));

            Assert.That(productsSection.Displayed, Is.True, "The products section is not displayed.");

            var totalPriceLabel = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElement(By.XPath(ShoppingLocators.Locators["expensesDetails_Xpath"])));

            Assert.That(totalPriceLabel.Displayed, Is.True, "The total price is not displayed.");
            TestSteps.StepLogger(driver, test, Status.Pass, "The total amount to pay is displayed correctly.", null!, true);
        }
        catch (Exception exception)
        {
            ExceptionManager.TestFailureHandler(driver, report, test, "The total amount to pay is not shown.", exception, true);
        }
    }

    public static void BuyNowStep(IWebDriver driver, ExtentReports report, ExtentTest test)
    {
        TestSteps.SetStepNumber();

        try
        {
            Thread.Sleep(5000);

            var buyNowButton = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElement(By.XPath(ShoppingLocators.Locators["buyNowButton_Xpath"])));

            Assert.That(buyNowButton.Displayed, Is.True, "The buy now button is not displayed.");

            buyNowButton.Click();

            var headerLabel = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => d.FindElement(By.XPath(string.Format(ShoppingLocators.Locators["confirmPage_Xpath"], "Confirma tu compra"))));

            Assert.That(headerLabel.Displayed, Is.True, "The header label is not displayed.");

            TestSteps.StepLogger(driver, test, Status.Pass, "The confirm shopping page is displayed.", null!, true);
        }
        catch (Exception exception)
        {
            ExceptionManager.TestFailureHandler(driver, report, test, "The confirm shopping failed.", exception, true);
        }
    }
}