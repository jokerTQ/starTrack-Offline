namespace BiliSdk
{
	public class ErrorCode
	{
		public const int PAY_FAIL = 1001;

		public const int SERVER_ERROR = 2001;

		public const int INTERNET_UNREACHABLE = 2002;

		public const int NOT_LOGIN_OR_TIMEOUT = 3001;

		public const int NOT_LOGIN_OR_TIMEOUT2 = 3002;

		public const int LOOUT_FAILED = 3003;

		public const int REGISTER_CANCEL = 6001;

		public const int LOGIN_CANCEL = 6002;

		public const int CHECK_PAY_TIMEOUT = 7004;

		public const int UID_NOT_MATCH = 7005;

		public const int NEED_NOFIYZONE_BEFORE_PAY = 8001;

		public const int LOGIN_CLOSE = 91001;

		public const int INVALID_APP_KEY = -1;

		public const int INVALID_LOGIN_TOKEN = -2;

		public const int INVALID_API = -3;

		public const int GUEST_PAY_CLOSE = -15;

		public const int NOT_LOGIN = -101;

		public const int ACCOUNT_BANNED = -102;

		public const int SCORE_NOT_ENOUGH = -103;

		public const int COIN_NOT_ENOUGH = -104;

		public const int VERIFY_PIC_NOT_MATCH = -105;

		public const int LOTTERY_NOT_START = -201;

		public const int LOTTERY_END = -202;

		public const int WEBSITE_FEATURES = -203;

		public const int REQUEST_ERROR = -400;

		public const int ACCESS_DENY = -403;

		public const int SERVER_MAINTAINED = -444;

		public const int SERVER_INNER_ERROR = -500;

		public const int SERVER_SYSTEM_ERROR = -501;

		public const int SERVER_API_ERROR = -502;

		public const int SERVER_REQUEST_TO_FAST = -503;

		public const int MAIL_FORMAT_INVALID = -621;

		public const int PASSWORD_REVEALED = -628;

		public const int ACCOUNT_NOT_ACTIVE = 500001;

		public const int PASSWORD_WRONG = 500002;

		public const int ACCOUNT_NOT_EXIST = 500003;

		public const int PASSWORD_WRONG_TOO_MANY_TIMES = 500004;

		public const int ACCOUNT_TOO_LONG = 500005;

		public const int PASSWORD_TOO_SHORT = 500006;

		public const int ACCOUNT_INVALID = 500007;

		public const int ACCOUNT_ALREADY_EXIST = 500008;

		public const int MAIL_ALREADY_REGISTERED = 500009;

		public const int USELESS_ACTIVTION_CODE = 500010;

		public const int ACTIVTION_CODE_HAS_BEEN_USED = 500011;

		public const int NOT_NEED_ACTIVTION = 500012;

		public const int ACTIVTION_FAIL = 500013;

		public const int ACTIVTION_CODE_NOT_MATCH_GAME = 500014;

		public const int PHONE_NO_INVALID = 500015;

		public const int PHONE_NO_ALREADY_EXIST = 500016;

		public const int SEND_VERIFY_CODE_FAIL = 500017;

		public const int ADD_TRADE_FAIL = 500018;

		public const int ACCOUNT_NOT_EXIST2 = 500019;

		public const int USER_NAME_OR_PASSWORD_TOO_SHORT = 500020;

		public const int USER_NAME_TOO_LONG = 500021;

		public const int USER_NAME_ALREADY_EXIST = 500020;

		public const int PASSWORD_WRONG2 = 500020;

		public const int SERVER_REQUEST_SETTING_ERROR = 600000;

		public const int CIRCUIT_BREAKER = 60005;

		public const int LIMITING = 60006;

		public const int JSON_DESERIALIZE_ERROR = -10001;

		public const int ACTIVATION_OVER_LIMIT = -624;

		public const int LOGIN_RSA_EXPIRED = -662;

		public const int MAIN_SITE_UNKNOWN_ERROR = -900001;

		public const int PASSWORD_NOT_SECURITY = -500024;

		public const int REGISTER_TOO_FREQUENT = -707;

		public const int GAME_OFF_TO_CLOSE_PAY = -14;

		public const int CLOSE_GUEST_REGISTER = -900;

		public const int VERIFY_SEND_OVER_LIMIT = 500025;

		public const int SERVER_CONNECTING_FAIL = 900000;
	}
}
