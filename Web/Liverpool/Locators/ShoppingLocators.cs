namespace TestLab.Web.Liverpool.Locators;

public class ShoppingLocators
{
    public static readonly Dictionary<string, string> Locators = new()
    {
        { "searchInput_Xpath", "//input[@aria-label='Buscar por producto, categoría y más...']" },
        { "productSuggestions_Xpath", "//div//a//span//span[contains(text(), '{0}')]" },
        { "productList_Xpath", "//h3[contains(@class, 'a-card-description') and contains(text(), '{0}')]" },
        { "productNameLabel_Xpath", "//h1[@class='a-product__information--title']" },
        { "productSizeAttribute_Xpath", "//div[contains(@class, 'attributeAccordionContainer size')]" },
        //{ "sizeButton_Id", "" },
        { "sizeListItem_Xpath", "//a[contains(text(), '{0}')]" },
        { "sizeOption_Xpath", "//button[contains(normalize-space(), '{0}')]" },
        { "addShoppingBagButton_Id", "opc_pdp_addCartButton" },
        { "modal_Xpath", "//div//h5[contains(@class, 'modal-title') and contains(text(), '{0}')]" },
        { "declineWarrantyButton_Xpath", "//button[contains(text(), 'No, gracias')]" },
        { "acceptWarrantyButton_Xpath", "//button[contains(text(), 'Agregar garantía')]" },
        { "topAlert_Xpath", "//div[contains(@class, 'm-mdc__snackbarLabel') and contains(text(), '{0}')]" },
        { "shoppingBagButton_Xpath", "//button//i[contains(@class, 'icon-headerBag')]" },
        { "headerLabel_Xpath", "//div[@class='textHeading']//span[contains(text(), 'Mi Bolsa')]" },
        { "shoppingBagProductList_Xpath", "//div[@class='t-myBag__productList']" },
        { "expensesDetails_Xpath", "//div[@class='m-breakdownExpenses']" },
        { "buyNowButton_Xpath", "//button[contains(text(), 'Comprar ahora')]" },
        { "confirmPage_Xpath", "//h4[contains(text(), 'Confirma tu compra')]" }
    };
}