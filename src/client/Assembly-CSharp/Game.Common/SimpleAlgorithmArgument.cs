namespace Game.Common
{
	public class SimpleAlgorithmArgument<T> : IAlgorithmArgument<T>, IAlgorithmStartArgument<T>
	{
		private T _start;

		private T _end;

		public T Start
		{
			get
			{
				return _start;
			}
			set
			{
				_start = value;
			}
		}

		public T Target
		{
			get
			{
				return _end;
			}
			set
			{
				_end = value;
			}
		}
	}
}
