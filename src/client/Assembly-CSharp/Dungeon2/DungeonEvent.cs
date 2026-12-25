using System;
using System.Collections.Generic;
using Game.Core.Event;

namespace Dungeon2
{
	public class DungeonEvent : EventBase
	{
		public static readonly DungeonEvent Empty = new DungeonEvent();

		public List<int> Intargs { get; set; }

		public List<string> Strargs { get; set; }

		public void Reset()
		{
			if (Intargs != null)
			{
				Intargs.Clear();
			}
			if (Strargs != null)
			{
				Strargs.Clear();
			}
		}

		public void AddIntArg(int v)
		{
			if (Intargs == null)
			{
				Intargs = new List<int>();
			}
			Intargs.Add(v);
		}

		public void AddIntArg(IEnumerable<int> list)
		{
			if (Intargs == null)
			{
				Intargs = new List<int>();
			}
			Intargs.AddRange(list);
		}

		public void AddStrArg(string v)
		{
			if (Strargs == null)
			{
				Strargs = new List<string>();
			}
			Strargs.Add(v);
		}

		public void AddStrArg(IEnumerable<string> list)
		{
			if (Strargs == null)
			{
				Strargs = new List<string>();
			}
			Strargs.AddRange(list);
		}

		public bool HasIntValue(int length = 1)
		{
			if (length <= 0)
			{
				throw new Exception("Invalid Length Value: " + length);
			}
			return Intargs != null && Intargs.Count >= length;
		}

		public bool HasStrValue(int length = 1)
		{
			if (length <= 0)
			{
				throw new Exception("Invalid Length Value: " + length);
			}
			return Strargs != null && Strargs.Count >= length;
		}
	}
}
