namespace TestLab.Utilities;

public static class Settings
{
    public static IWebDriver InitializeBrowser(BrowserDriver browser, bool headless)
    {
        try
        {
            IWebDriver driver = browser switch
            {
                BrowserDriver.Chrome => new ChromeDriver(CreateChromeOptions(headless)),
                BrowserDriver.Edge => new EdgeDriver(CreateEdgeOptions(headless)),
                BrowserDriver.Firefox => new FirefoxDriver(CreateFirefoxOptions(headless)),
                _ => throw new ArgumentOutOfRangeException(nameof(browser), browser, "Unsupported browser")
            };

            return ConfigureDriver(driver, headless);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error initializing browser: {ex.Message}");
            throw;
        }
    }

    public static async Task<IBrowser> InitializeBrowserAsync(BrowserDriver browser, bool headless)
    {
        var playwright = await Playwright.CreateAsync();

        try
        {
            return browser switch
            {
                BrowserDriver.Chromium => await playwright.Chromium.LaunchAsync(CreateLaunchOptions(headless)),
                BrowserDriver.Webkit => await playwright.Webkit.LaunchAsync(CreateLaunchOptions(headless)),
                BrowserDriver.Firefox => await playwright.Firefox.LaunchAsync(CreateLaunchOptions(headless)),
                _ => throw new ArgumentOutOfRangeException(nameof(browser), browser, "Unsupported browser")
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error initializing browser: {ex.Message}");
            throw;
        }
    }

    public static async Task<IAPIRequestContext> SetRequestContextAsync(string baseUri)
    {
        var playwright = await Playwright.CreateAsync();

        return await playwright.APIRequest.NewContextAsync(new()
        {
            BaseURL = baseUri,
            IgnoreHTTPSErrors = true
        });
    }

    private static ChromeOptions CreateChromeOptions(bool headless)
    {
        var options = new ChromeOptions();

        if (headless)
            options.AddArgument("--headless=new");

        return options;
    }

    private static EdgeOptions CreateEdgeOptions(bool headless)
    {
        var options = new EdgeOptions();

        if (headless)
            options.AddArgument("--headless=new");

        return options;
    }

    private static FirefoxOptions CreateFirefoxOptions(bool headless)
    {
        var options = new FirefoxOptions();

        if (headless)
            options.AddArgument("--headless");

        return options;
    }

    private static BrowserTypeLaunchOptions CreateLaunchOptions(bool headless)
    {
        return new BrowserTypeLaunchOptions
        {
            Headless = headless,
            Args = ["--start-maximized"]
        };
    }

    private static IWebDriver ConfigureDriver(IWebDriver driver, bool headless)
    {
        if (headless)
            driver.Manage().Window.Size = new Size(1920, 1080);
        else
            driver.Manage().Window.Maximize();

        return driver;
    }
}

public enum BrowserDriver
{
    [Display(Name = "Chrome")]
    Chrome = 1,
    [Display(Name = "Edge")]
    Edge = 2,
    [Display(Name = "Firefox")]
    Firefox = 3,
    [Display(Name = "Chromium")]
    Chromium = 4,
    [Display(Name = "Webkit")]
    Webkit = 5
}