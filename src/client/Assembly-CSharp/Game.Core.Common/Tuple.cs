namespace Game.Core.Common
{
	public class Tuple<T1, T2>
	{
		public T1 Item1 { get; private set; }

		public T2 Item2 { get; private set; }

		public Tuple(T1 item1, T2 item2)
		{
			Item1 = item1;
			Item2 = item2;
		}
	}
	public class Tuple<T1, T2, T3> : Tuple<T1, T2>
	{
		public T3 Item3 { get; private set; }

		public Tuple(T1 item1, T2 item2, T3 item3)
			: base(item1, item2)
		{
			Item3 = item3;
		}
	}
	public class Tuple<T1, T2, T3, T4> : Tuple<T1, T2, T3>
	{
		public T4 Item4 { get; private set; }

		public Tuple(T1 item1, T2 item2, T3 item3, T4 item4)
			: base(item1, item2, item3)
		{
			Item4 = item4;
		}
	}
	public class Tuple<T1, T2, T3, T4, T5> : Tuple<T1, T2, T3, T4>
	{
		public T5 Item5 { get; private set; }

		public Tuple(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5)
			: base(item1, item2, item3, item4)
		{
			Item5 = item5;
		}
	}
	public class Tuple<T1, T2, T3, T4, T5, T6> : Tuple<T1, T2, T3, T4, T5>
	{
		public T6 Item6 { get; private set; }

		public Tuple(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6)
			: base(item1, item2, item3, item4, item5)
		{
			Item6 = item6;
		}
	}
	public class Tuple<T1, T2, T3, T4, T5, T6, T7> : Tuple<T1, T2, T3, T4, T5, T6>
	{
		public T7 Item7 { get; private set; }

		public Tuple(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7)
			: base(item1, item2, item3, item4, item5, item6)
		{
			Item7 = item7;
		}
	}
	public class Tuple<T1, T2, T3, T4, T5, T6, T7, T8> : Tuple<T1, T2, T3, T4, T5, T6, T7>
	{
		public T8 Item8 { get; private set; }

		public Tuple(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7, T8 item8)
			: base(item1, item2, item3, item4, item5, item6, item7)
		{
			Item8 = item8;
		}
	}
}
