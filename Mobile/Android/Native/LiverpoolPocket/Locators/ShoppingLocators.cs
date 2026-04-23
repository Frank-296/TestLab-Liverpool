namespace TestLab.Mobile.Android.Native.LiverpoolPocket.Locators;

public class ShoppingLocators
{
	public static readonly Dictionary<String, String> Locators = new()
	{
		{ "searchButton_Id", "mx.com.liverpool.shoppingapp:id/edt_header_searchbar_old" },
		{ "searchInput_Id", "mx.com.liverpool.shoppingapp:id/edt_header_searchbar" },
		{ "productSuggestions_Xpath", "//android.widget.TextView[@resource-id='mx.com.liverpool.shoppingapp:id/typeahead_title' and contains(@text, '{0}')]" },
		{ "productList_Xpath", "//android.widget.TextView[@resource-id='mx.com.liverpool.shoppingapp:id/title_item_plp' and contains(@text, '{0}')]" },
		{ "productNameLabel_Id", "mx.com.liverpool.shoppingapp:id/tv_displayName" },
		{ "productAttributesSection_Id", "mx.com.liverpool.shoppingapp:id/fragment_gid" },
        //{ "autoSelectedSizeOption_Xpath", "//android.widget.TextView[@resource-id='mx.com.liverpool.shoppingapp:id/tv_gip_box_tag_title']" },
        { "sizeButton_Id", "mx.com.liverpool.shoppingapp:id/constraintLayout_modalSizeTitleSection" },
        { "sizeListItem_Xpath", "//android.widget.TextView[@resource-id='mx.com.liverpool.shoppingapp:id/titleMenu' and contains(@text, '{0}')]" },
        { "sizeOption_Xpath", "//android.widget.TextView[@resource-id='mx.com.liverpool.shoppingapp:id/tv_gip_box_tag_title' and contains(@text, '{0}')]" },
		{ "addShoppingBagButton_Id", "mx.com.liverpool.shoppingapp:id/btnAddMyBag" },
		{ "modal_Xpath", "//android.widget.TextView[@resource-id='mx.com.liverpool.shoppingapp:id/title_header_txt' and contains(@text, '{0}')]" },
		{ "declineWarrantyButton_Id", "mx.com.liverpool.shoppingapp:id/btnNotThanks" },
		{ "acceptWarrantyButton_Id", "mx.com.liverpool.shoppingapp:id/btnAceptWarranty" },
		{ "topAlert_Xpath", "//android.widget.TextView[@resource-id='mx.com.liverpool.shoppingapp:id/text_advertisement' and contains(@text, '{0}')]" },
		{ "shoppingBagButton_Id", "mx.com.liverpool.shoppingapp:id/btn_header_bag" },
		{ "headerLabel_Xpath", "//android.widget.TextView[@resource-id='mx.com.liverpool.shoppingapp:id/txt_header_title' and contains(@text, '{0}')]" },
		{ "shoppingBagProductsSection_Id", "mx.com.liverpool.shoppingapp:id/items_products" },
		{ "shoppingBagAmountLabel_Id", "mx.com.liverpool.shoppingapp:id/text_shoppingbag_amount" }
	};
}