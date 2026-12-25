using Game.WebApi;

namespace Game.Player.Acc
{
	public sealed class AccException : WebApiException
	{
		public AccException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			switch (no)
			{
			case 33:
				return "Account not found";
			case 34:
				return "Account or redeem code not found";
			case 35:
				return "The given account has been blocked for account redemption";
			case 36:
				return "The given device UID has been blocked for account redemption";
			case 37:
				return "sdk token verify fail, errno:" + (string)args[0];
			case 38:
				return "create acc fail, errno:" + (string)args[0] + "," + (string)args[1];
			case 39:
				return "ask titan token fail, errno:" + (string)args[0] + "," + (string)args[1];
			case 41:
				return "Registered account quota is full";
			case 42:
				return "find account error";
			default:
				return base.ToMessage(no, args);
			}
		}
	}
}
