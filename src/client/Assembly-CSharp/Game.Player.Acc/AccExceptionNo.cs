using Game.WebApi;

namespace Game.Player.Acc
{
	public class AccExceptionNo : WebApiExceptionNo
	{
		public const int WEB_API_ACC_NOT_FOUND = 33;

		public const int WEB_API_ACC_OR_CODE_NOT_FOUND = 34;

		public const int WEB_API_ACC_BLOCKED = 35;

		public const int WEB_API_DUID_BLOCKED = 36;

		public const int WEB_API_SDK_TOKEN_VERIFY_ERROR = 37;

		public const int WEB_API_CREATE_ACC_ERROR = 38;

		public const int WEB_API_ASK_TITAN_TOKEN_ERROR = 39;

		public const int WEB_API_CB_SDK_ACC_NOT_ACTIVE = 40;

		public const int WEB_API_REGISTRANT_ACC_QUOTA_FULL = 41;

		public const int WEB_API_FIND_ACC_ERROR = 42;
	}
}
