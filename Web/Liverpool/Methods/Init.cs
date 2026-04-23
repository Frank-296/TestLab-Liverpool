namespace TestLab.Web.Liverpool.Methods;

public class Init
{
    public static void LaunchLiverpoolStep(IWebDriver driver, ExtentReports report, ExtentTest test, string environmentUrl)
    {
        TestSteps.SetStepNumber();

        try
        {
            driver.Navigate().GoToUrl(environmentUrl);

            var loadPage = new WebDriverWait(driver, TimeSpan.FromSeconds(10))
                .Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState")!.Equals("complete"));

            Assert.That(loadPage, Is.True);
            TestSteps.StepLogger(driver, test, Status.Pass, "The application launched successfully.", null!, true);

            // Dado que Liverpool tiene 2FA útilizaré las cookies de mi sesión iniciada previamente exportadas en un JSON
            var filePath = "C:\\Users\\frank\\Downloads\\cookies.json";

            if (File.Exists(filePath))
            {
                var json = File.ReadAllText(filePath);
                var cookies = System.Text.Json.JsonSerializer.Deserialize<List<Dictionary<string, object>>>(json);

                var targetHost = new Uri(environmentUrl).Host; // Obtener la url base "www.liverpool.com.mx".

                foreach (var c in cookies)
                {
                    var domain = c["domain"].ToString();

                    // Solo aceptar cookies de Liverpool para que Selenium no se rompa.
                    if (!domain.Contains("liverpool.com.mx"))
                        continue;

                    // Selenium requiere que coincida con el host actual porque sino se rompe.
                    var normalizedDomain = targetHost;

                    DateTime? expiry = null;

                    if (c.ContainsKey("expirationDate"))
                    {
                        var raw = double.Parse(c["expirationDate"].ToString(), System.Globalization.CultureInfo.InvariantCulture);
                        var seconds = Convert.ToInt64(Math.Floor(raw));
                        expiry = DateTimeOffset.FromUnixTimeSeconds(seconds).DateTime;
                    }

                    var cookie = new OpenQA.Selenium.Cookie(
                        c["name"].ToString(),
                        c["value"].ToString(),
                        normalizedDomain, // usar el host actual
                        c["path"].ToString(),
                        expiry
                    );

                    driver.Manage().Cookies.AddCookie(cookie);
                }

                // Importante, refrescar el navegador para que las cookies se apliquen correctamente
                driver.Navigate().Refresh();
            }
        }
        catch (Exception exception)
        {
            ExceptionManager.TestFailureHandler(driver, report, test, "The application launch failed.", exception, true);
        }
    }
}