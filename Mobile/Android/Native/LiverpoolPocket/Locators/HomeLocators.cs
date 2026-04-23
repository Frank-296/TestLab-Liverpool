namespace TestLab.Mobile.Android.Native.LiverpoolPocket.Locators;

public class HomeLocators
{
	public static readonly Dictionary<String, String> Locators = new()
	{
		{ "permissionQuestionLabel_Id", "mx.com.liverpool.shoppingapp:id/tv_ask_to_permission" },
        { "denyPermissionButton_Id", "mx.com.liverpool.shoppingapp:id/btn_deny_permission" },
        { "allowPermissionButton_Id", "mx.com.liverpool.shoppingapp:id/btn_allow_permission" },
        { "introLabel_Id", "mx.com.liverpool.shoppingapp:id/welcome_title" },
        { "skipIntroButton_Id", "mx.com.liverpool.shoppingapp:id/skip_action" }
    };
}