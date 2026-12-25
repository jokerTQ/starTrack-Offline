using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Battle
{
	[JsonObject(MemberSerialization.OptIn)]
	public class BattleAttackInfo : IDisposable
	{
		[JsonProperty("caster")]
		public List<int> caster;

		[JsonProperty("skill")]
		public int skill;

		[JsonProperty("target")]
		public Point target;

		[JsonProperty("is_opening")]
		public bool isOpening;

		[JsonProperty("is_main_skill")]
		public bool isMainSkill;

		[JsonProperty("total_damage")]
		public int totalDamage;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("attackees_info")]
		public Dictionary<int, AttackeeInfo> attackeeInfo;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("extra_status")]
		public Dictionary<int, List<StatusData>> extraStatus;

		[JsonProperty("cost_update")]
		public RoleDataUpdate costUpdate;

		[JsonProperty("roles_data_update")]
		public RoleDataUpdate roleDataUpdate;

		public void Dispose()
		{
			caster.Clear();
			target = null;
			if (attackeeInfo != null && attackeeInfo.Count > 0)
			{
				foreach (AttackeeInfo value in attackeeInfo.Values)
				{
					value.Dispose();
				}
				attackeeInfo.Clear();
			}
			attackeeInfo = null;
			if (extraStatus != null && extraStatus.Count > 0)
			{
				using (Dictionary<int, List<StatusData>>.ValueCollection.Enumerator enumerator2 = extraStatus.Values.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current != null && enumerator2.Current.Count > 0)
						{
							enumerator2.Current.Clear();
						}
					}
				}
				extraStatus.Clear();
			}
			if (costUpdate != null)
			{
				costUpdate.Dispose();
			}
			costUpdate = null;
			if (roleDataUpdate != null)
			{
				roleDataUpdate.Dispose();
			}
			roleDataUpdate = null;
		}
	}
}
