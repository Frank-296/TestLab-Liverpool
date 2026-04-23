using TestLab.Mobile.Android.Native.LiverpoolPocket.BusinessProcesses;
using TestLab.Mobile.Android.Native.LiverpoolPocket.Sections;
using TestLab.Mobile.Android.Native.LiverpoolPocket.Methods;

namespace TestLab.Mobile.Android.Native.LiverpoolPocket.TestCases;

[TestFixture]
public class ShoppingTestCases
{
    private AndroidDriver driver;
    private ExtentReports report;
    private ExtentTest? test;

    private string packageName;
    private string appPackagePath;
    private string deviceSerialNumber;
    private string resultsPath;

    [SetUp]
    public void BeforeTest()
    {
        packageName = "mx.com.liverpool.shoppingapp";
        appPackagePath = null!;
        deviceSerialNumber = "R58R50AQ4HT";
        resultsPath = Evidences.GetResultsPath(TestOperatingSystem.Android, "LiverpoolPocket", this.GetType().Name, TestContext.CurrentContext.Test.Name, TestPlatform.Mobile, TestApplicationType.Native);
        report = Evidences.GenerateReport(resultsPath, Guid.NewGuid());

        TestSteps.Step = 0;

        driver = Init.LaunchLiverpoolPocketStep(packageName, appPackagePath, deviceSerialNumber);

        Assert.That(driver, Is.Not.Null, "Appium driver was not initialized");
    }

    [TearDown]
    public void AfterTest()
    {
        try
        {
            report?.Flush();
        }
        finally
        {
            driver?.Dispose();
            AppiumService.Stop();
        }
    }

    [Test]
    public void Search_Product()
    {
        var description = "Search product.";

        test = report.CreateTest(nameof(Search_Product), description);

        var testData = Evidences.GetTestDataFile(TestOperatingSystem.Android, "LiverpoolPocket", this.GetType().Name, nameof(Search_Product), "Search_Product.xlsx", TestPlatform.Mobile, TestApplicationType.Native);

        Assert.That(testData, Is.Not.Null, "Test data file not found");

        var dataPool = Mapper.MapData(testData);

        Init.LaunchApplicationValidationStep(driver, report, test);
        Shopping.SearchProductStep(driver, dataPool, report, test);
        Shopping.SelectProductStep(driver, dataPool, report, test);
    }

    [Test]
    public void Add_Product()
    {
        var description = "Add product to shopping bag.";
        test = report.CreateTest(nameof(Add_Product), description);

        var testData = Evidences.GetTestDataFile(TestOperatingSystem.Android, "LiverpoolPocket", this.GetType().Name, nameof(Add_Product), "Add_Product.xlsx", TestPlatform.Mobile, TestApplicationType.Native);

        Assert.That(testData, Is.Not.Null, "Test data file not found");

        var dataPool = Mapper.MapData(testData);

        Init.LaunchApplicationValidationStep(driver, report, test);
        MenuSection.SelectMenuOptionStep(driver, dataPool, report, test);
        Shopping.SearchProductStep(driver, dataPool, report, test);
        Shopping.SelectProductStep(driver, dataPool, report, test);
        Shopping.AddProductToShoppingBagStep(driver, report, test);
        Shopping.VerifyShoppingBagStep(driver, report, test);
    }
}