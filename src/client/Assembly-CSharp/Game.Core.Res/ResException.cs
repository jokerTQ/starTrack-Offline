using Game.Core.Common;

namespace Game.Core.Res
{
	public sealed class ResException : ExceptionBase
	{
		public ResException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			switch (no)
			{
			case 1:
				return $"Failed to build resource: {args[0]}";
			case 2:
				return $"Failed to post-build resource: {args[0]}";
			case 3:
				return $"Failed to cast resource object from '{args[0]}' type to '{args[1]}' type";
			default:
				return string.Empty;
			}
		}
	}
}
