using System.Collections.Generic;
using Game.Common;
using Game.Core.Common.Json;
using Game.Player.Role;
using Newtonsoft.Json;

namespace Game.Player.Friend
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class Friend
	{
		public RoleData helper;

		[JsonProperty("uid")]
		public string uid;

		[JsonProperty("ptype")]
		public int otype;

		[JsonProperty("pid")]
		public string oid;

		[JsonProperty("alv")]
		public int alv;

		[JsonProperty("blv")]
		public int blv;

		[JsonProperty("friendnum")]
		public int friendnum;

		[JsonProperty("rid")]
		public int rid;

		[JsonProperty("rlv")]
		public int rlv;

		[JsonProperty("rbp")]
		public int rbp;

		[JsonProperty("updatetime")]
		public int updatetime;

		[JsonProperty("playername")]
		public string playername;

		[JsonProperty("teamname")]
		public string teamname;

		[JsonProperty("context")]
		public string context;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("tdatas")]
		public Dictionary<int, int> towerData;

		[JsonProperty("attrbonus")]
		public int attrBonus;

		[JsonProperty("gname")]
		public string guild_name;

		[JsonProperty("age")]
		public int age;

		[JsonProperty("area")]
		public int area;

		[JsonProperty("sex")]
		public int sex;

		[JsonProperty("icon")]
		public int icon;

		public bool isFriend;

		public int GetHighestStage(int group)
		{
			if (towerData == null || !towerData.ContainsKey(group))
			{
				return 0;
			}
			return towerData[group];
		}

		public string currentName()
		{
			return CommonUtil.PFullName(playername, otype, oid);
		}

		public string GetAttrBonusText()
		{
			return (attrBonus == 0) ? string.Empty : $"+{attrBonus}";
		}
	}
}
