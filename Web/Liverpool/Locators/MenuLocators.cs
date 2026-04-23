namespace TestLab.Web.Liverpool.Locators;

public class MenuLocators
{
    public static readonly Dictionary<string, string> Locators = new()
    {
        { "menuButton_Xpath", "//button[.//span[contains(@class,'font-semibold') and normalize-space()='Categorías']]" },
        { "categoryOption_Xpath", "//span[normalize-space()='{0}']" },
        { "subcategoryOption_Xpath", "//h1[normalize-space()='{0}']/ancestor::div[1]//a[@aria-label='{1}']" },
    };
}