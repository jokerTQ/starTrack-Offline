using Game.Core.Event;

namespace Game.Player.LoginBonus
{
	public sealed class LoginBonusEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public LoginBonusEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
