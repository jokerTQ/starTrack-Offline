using System.Collections.Generic;
using Game.Player.Guild;

public class SortBoard : IComparer<GuildLogInfo>
{
	public int Compare(GuildLogInfo x, GuildLogInfo y)
	{
		return x.time.CompareTo(y.time);
	}
}
