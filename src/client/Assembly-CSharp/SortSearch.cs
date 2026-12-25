using System.Collections.Generic;
using Game.Player.Guild;

public class SortSearch : IComparer<GuildSimpleInfo>
{
	public int Compare(GuildSimpleInfo x, GuildSimpleInfo y)
	{
		return x.UpdateTime.CompareTo(y.UpdateTime);
	}
}
