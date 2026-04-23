namespace TestLab.Mobile.Android.Native.LiverpoolPocket.Locators;

public class MenuLocators
{
    public static readonly Dictionary<String, String> Locators = new()
    {
        { "bottomMenu_Id", "mx.com.liverpool.shoppingapp:id/bottom_navigation" },
        { "menuOption_Xpath", "//android.widget.FrameLayout[@content-desc='{0}']" }
    };
}