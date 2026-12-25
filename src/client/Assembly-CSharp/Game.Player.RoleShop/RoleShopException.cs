using Game.Core.Common;

namespace Game.Player.RoleShop
{
	public sealed class RoleShopException : ExceptionBase
	{
		public RoleShopException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			return string.Empty;
		}
	}
}
