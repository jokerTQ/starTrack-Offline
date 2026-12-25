using System;
using System.Collections.Generic;
using Game.Common;
using Newtonsoft.Json;

namespace Game.Player.Battle
{
	[JsonObject(MemberSerialization.OptIn)]
	public class AttackeeInfo : IDisposable
	{
		[JsonProperty("show_hp_diff")]
		public bool shoHpDiff;

		[JsonProperty("diff_hp")]
		public int diffHp;

		[JsonProperty("show_ep_diff")]
		public bool shoEpDiff;

		[JsonProperty("diff_ep")]
		public int diffEp;

		[JsonProperty("show_cp_diff")]
		public bool shoCpDiff;

		[JsonProperty("diff_cp")]
		public int diffCp;

		[JsonProperty("is_hit")]
		public bool isHit = true;

		[JsonProperty("is_critical")]
		public bool isCritical;

		[JsonProperty("is_overcoming")]
		public bool isOvercoming;

		[JsonProperty("is_counterattack")]
		public bool isCounterattack;

		[JsonProperty("is_guard")]
		public bool isGuard;

		[JsonProperty("is_resistant")]
		public bool isResistant;

		[JsonProperty("is_reflected")]
		public bool isReflected;

		[JsonProperty("cancel_spell")]
		public bool cancelSpell;

		[JsonProperty("show_mob_info")]
		public bool showMobInfo;

		[JsonProperty("is_delay")]
		public bool isDelay;

		[JsonProperty("new_position")]
		public Point newPosition;

		[JsonProperty("status")]
		public List<StatusData> status = new List<StatusData>();

		public void Dispose()
		{
			newPosition = null;
			if (status != null && status.Count > 0)
			{
				for (int i = 0; i < status.Count; i++)
				{
					status[i].Dispose();
				}
				status.Clear();
			}
			status = null;
		}
	}
}
