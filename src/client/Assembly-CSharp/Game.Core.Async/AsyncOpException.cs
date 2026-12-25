using Game.Core.Common;

namespace Game.Core.Async
{
	public sealed class AsyncOpException : ExceptionBase
	{
		public AsyncOpException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			switch (no)
			{
			case 1:
				return "Failed to generate an unique ID";
			case 2:
				return $"Failed to init async operation: {args[0]}";
			case 3:
				return $"Failed to execute async operation: {args[0]}";
			case 4:
				return $"Failed to resolve async operation: {args[0]}";
			case 5:
				return "Async operation timeout";
			case 6:
				return "Too many async operations in managed pool";
			default:
				return string.Empty;
			}
		}
	}
}
