namespace TestLab.Utilities;

public class AppiumService
{
    public static AppiumLocalService Service { get; set; } = default!;

    public static AppiumLocalService Start()
    {
        var builder = new AppiumServiceBuilder();

        Service = builder.UsingAnyFreePort().Build();
        Service.Start();
        return Service;
    }

    public static void Stop() => Service.Dispose();
}