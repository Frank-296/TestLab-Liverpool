using TestLab.Web.Liverpool.BusinessProcesses;
using TestLab.Web.Liverpool.Methods;
using TestLab.Web.Liverpool.Sections;

namespace TestLab.Web.Liverpool.TestCases;

[TestFixture]
public class ShoppingTestCases
{
    private IWebDriver driver;
    private ExtentReports report;
    private ExtentTest? test;
    private string environmentUrl;
    private string resultsPath;

    [SetUp]
    public void BeforeTest()
    {
        environmentUrl = "https://www.liverpool.com.mx/tienda/home/";
        resultsPath = Evidences.GetResultsPath(null, "Liverpool", this.GetType().Name, TestContext.CurrentContext.Test.Name, TestPlatform.Web, null);
        report = Evidences.GenerateReport(resultsPath, Guid.NewGuid());
        driver = Settings.InitializeBrowser(BrowserDriver.Chrome, false);

        TestSteps.Step = 0;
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
        }
    }

    [Test]
    public void Search_Product()
    {
        var description = "Search product.";

        test = report.CreateTest(nameof(Search_Product), description);

        var testData = Evidences.GetTestDataFile( null, "Liverpool", this.GetType().Name, nameof(Search_Product), "Search_Product.xlsx", TestPlatform.Web, null);
        var dataPool = Mapper.MapData(testData);

        Init.LaunchLiverpoolStep(driver, report, test, environmentUrl);
        Shopping.SearchProductStep(driver, dataPool, report, test);
        Shopping.SelectProductStep(driver, dataPool, report, test);
    }

    [Test]
    public void Filter_Product()
    {
        var description = "Filter product.";

        test = report.CreateTest(nameof(Filter_Product), description);

        var testData = Evidences.GetTestDataFile(null, "Liverpool", this.GetType().Name, nameof(Filter_Product), "Filter_Product.xlsx", TestPlatform.Web, null);
        var dataPool = Mapper.MapData(testData);

        Init.LaunchLiverpoolStep(driver, report, test, environmentUrl);
        MenuSection.SelectMenuOptionStep(driver, dataPool, report, test);
        Shopping.SelectProductStep(driver, dataPool, report, test);
        Shopping.AddProductToShoppingBagStep(driver, report, test);
        Shopping.VerifyShoppingBagStep(driver, report, test);
        Shopping.BuyNowStep(driver, report, test);
    }

    [Test]
    public void Add_Product()
    {
        var description = "Add product to shopping bag.";
        test = report.CreateTest(nameof(Add_Product), description);

        var testData = Evidences.GetTestDataFile(null, "Liverpool", this.GetType().Name, nameof(Add_Product), "Add_Product.xlsx", TestPlatform.Web, null);
        var dataPool = Mapper.MapData(testData);

        Init.LaunchLiverpoolStep(driver, report, test, environmentUrl);
        Shopping.SearchProductStep(driver, dataPool, report, test);
        Shopping.SelectProductStep(driver, dataPool, report, test);
        Shopping.AddProductToShoppingBagStep(driver, report, test);
        Shopping.VerifyShoppingBagStep(driver, report, test);
    }
}
