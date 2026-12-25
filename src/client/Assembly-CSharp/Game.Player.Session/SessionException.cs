using Game.Common;
using Game.Core.Common;

namespace Game.Player.Session
{
	public sealed class SessionException : ExceptionBase
	{
		public SessionException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			switch (no)
			{
			case 1:
				return CommonUtil.GetText(100020001);
			case 2:
				return string.Format(CommonUtil.GetText(100020002), args[0]);
			case 3:
				return CommonUtil.GetText(100020003);
			case 4:
				return CommonUtil.GetText(100020004);
			case 5:
				return CommonUtil.GetText(100020005);
			case 16:
				return CommonUtil.GetText(100020006);
			case 17:
				return CommonUtil.GetText(100020007);
			case 18:
				return CommonUtil.GetText(100020008);
			case 19:
				return string.Format(CommonUtil.GetText(100020009), args[0], args[1]);
			case 32:
				return CommonUtil.GetText(100020010);
			case 33:
				return CommonUtil.GetText(100020011);
			case 34:
				return CommonUtil.GetText(100020012);
			case 35:
				return CommonUtil.GetText(100020013);
			case 36:
				return CommonUtil.GetText(100020014);
			case 37:
				return CommonUtil.GetText(100020015);
			case 38:
				return string.Format(CommonUtil.GetText(100020016), args[0]);
			case 48:
				return CommonUtil.GetText(100020017);
			case 49:
				return CommonUtil.GetText(100020018);
			default:
				return string.Empty;
			}
		}
	}
}
