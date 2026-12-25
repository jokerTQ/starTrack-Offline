using Game.Core.Common;

namespace Game.Player.Trigger
{
	public sealed class TriggerException : ExceptionBase
	{
		public TriggerException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			if (no == 1)
			{
				return $"Trigger ID {args[0]} is not triggerable";
			}
			return string.Empty;
		}
	}
}
