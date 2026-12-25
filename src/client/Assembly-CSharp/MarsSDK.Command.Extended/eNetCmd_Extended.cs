namespace MarsSDK.Command.Extended
{
	public enum eNetCmd_Extended
	{
		BillingActionV2 = 67,
		BillingActionV2_reply = 68,
		UJWEB_BILLING_GETTOKEN = 86,
		UJWEB_BILLING_GETTOKEN_REPLY = 87,
		RequestTelephoneVerifyStatus = 88,
		RequestTelephoneVerifyStatus_reply = 89,
		RequestTelephoneBindAction = 90,
		RequestTelephoneBindAction_reply = 91,
		RequestTelephonePassAction = 92,
		RequestTelephonePassAction_reply = 93,
		RequestPlayerInfos = 98,
		RequestPlayerInfos_reply = 99,
		RequestMobileMailAccount = 80,
		RequestMobileMailAccount_reply = 801,
		RequestMobileMailAccountbySns = 81,
		RequestMobileMailAccountbySns_reply = 811,
		LoginByMobileMailAccount = 82,
		LoginByMobileMailAccount_reply = 821,
		ForgotMobileMailAccount = 83,
		ForgotMobileMailAccount_reply = 831,
		ModifyMobileMailAccountPassword = 84,
		ModifyMobileMailAccountPassword_reply = 841,
		SteamAction = 105,
		SteamAction_reply = 106
	}
}
