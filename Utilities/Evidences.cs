namespace TestLab.Utilities;

public class Evidences
{
    public static ExtentReports GenerateReport(string folderpath, Guid fileIdentifier)
    {
        var sparkReporter = new ExtentSparkReporter(Path.Combine(folderpath, $"{fileIdentifier}.html"));
        var extentReport = new ExtentReports();

        extentReport.AttachReporter(sparkReporter);
        extentReport.AddSystemInfo("OS", RuntimeInformation.OSDescription);
        extentReport.AddSystemInfo("Host name", Dns.GetHostName());
        extentReport.AddSystemInfo("Department", "QA");
        extentReport.AddSystemInfo("Username", Environment.UserName);

        sparkReporter.Config.Theme = Theme.Standard;
        sparkReporter.Config.Encoding = "UTF-8";
        sparkReporter.Config.DocumentTitle = "Execution report";
        sparkReporter.Config.ReportName = "Automation report";

        return extentReport;
    }

    private static string BuildPath(string applicationName, string className, string methodName, TestPlatform testPlatform, TestOperatingSystem? testOperatingSystem, TestApplicationType? testApplicationType, string folder)
    {
        var rootPath = Directory.GetParent(Directory.GetCurrentDirectory())!.Parent!.Parent!.FullName;
        var segments = new List<string> { rootPath, testPlatform.ToString() };

        if (testPlatform == TestPlatform.Mobile || testPlatform == TestPlatform.Desktop)
            segments.Add(testOperatingSystem.ToString()!);

        if (testPlatform == TestPlatform.Mobile && testApplicationType.HasValue)
            segments.Add(testApplicationType.Value.ToString());

        segments.Add(applicationName);
        segments.Add(folder);
        segments.Add(className);

        if (!string.IsNullOrEmpty(methodName))
            segments.Add(methodName);

        var fullPath = Path.Combine([.. segments]);

        if (!Directory.Exists(fullPath))
            Directory.CreateDirectory(fullPath);

        return fullPath;
    }

    public static string GetResultsPath(TestOperatingSystem? testOperatingSystem, string applicationName, string className, string methodName, TestPlatform testPlatform, TestApplicationType? testApplicationType) =>
        BuildPath(applicationName, className, methodName, testPlatform, testOperatingSystem, testApplicationType, "Results");

    public static byte[] GetTestDataFile(TestOperatingSystem? testOperatingSystem, string applicationName, string className, string methodName, string fileName, TestPlatform testPlatform, TestApplicationType? testApplicationType)
    {
        var folderPath = BuildPath(applicationName, className, methodName, testPlatform, testOperatingSystem, testApplicationType, "TestData");
        var filePath = Path.Combine(folderPath, fileName);
        return File.Exists(filePath) ? File.ReadAllBytes(filePath) : null!;
    }
}

public class Test
{
    public ExecutionStatus ExecutionStatus { get; set; }

    public HttpStatusCode? ExecutionStatusCode { get; set; }

    public string? ReportPath { get; set; }
}

public enum ExecutionStatus
{
    [Display(Name = "Does not exist")]
    DoesNotExist = 0,
    [Display(Name = "Stopped")]
    Stopped = 1,
    [Display(Name = "Failed")]
    Failed = 2,
    [Display(Name = "Passed")]
    Passed = 3
}

public enum TestPlatform
{
    [Display(Name = "Web")]
    Web = 1,
    [Display(Name = "API")]
    API = 2,
    [Display(Name = "Performance")]
    Performance = 3,
    [Display(Name = "Mobile")]
    Mobile = 4,
    [Display(Name = "Desktop")]
    Desktop = 5
}

public enum TestOperatingSystem
{
    [Display(Name = "Windows")]
    Windows = 1,
    [Display(Name = "Android")]
    Android = 2,
    [Display(Name = "iOS")]
    iOS = 3,
    [Display(Name = "macOS")]
    macOS = 4,
    [Display(Name = "Tizen")]
    Tizen = 5
}

public enum TestApplicationType
{
    [Display(Name = "Native")]
    Native = 1,
    [Display(Name = "Web")]
    Web = 2
}