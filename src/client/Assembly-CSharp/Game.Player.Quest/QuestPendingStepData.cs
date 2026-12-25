using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Game.Core.Common.Json;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using TitanUtil;

namespace Game.Player.Quest
{
	[JsonObject(MemberSerialization.OptIn)]
	public class QuestPendingStepData : IDisposable
	{
		[JsonProperty("killed_mobs")]
		[JsonConverter(typeof(LuaTableConverter))]
		private Dictionary<int, int> _killedMobs = new Dictionary<int, int>();

		[JsonProperty("won_battles")]
		[JsonConverter(typeof(LuaTableConverter))]
		private Dictionary<int, bool> _wonBattles = new Dictionary<int, bool>();

		public void Dispose()
		{
			if (_killedMobs != null && _killedMobs.Count > 0)
			{
				_killedMobs.Clear();
			}
			_killedMobs = null;
			if (_wonBattles != null && _wonBattles.Count > 0)
			{
				_wonBattles.Clear();
			}
			_wonBattles = null;
		}

		public override string ToString()
		{
			return "[QuestPendingStepData] WonBattle=" + ((_wonBattles == null) ? "0" : _wonBattles.Count.ToString()) + ", KilledMobs=" + ((_killedMobs == null) ? "0" : _killedMobs.Count.ToString());
		}

		public virtual bool HasWonBattle(int battleId)
		{
			return _wonBattles.ContainsKey(battleId) && _wonBattles[battleId];
		}

		public virtual int GetKilledMobCount(int mobId)
		{
			return _killedMobs.ContainsKey(mobId) ? _killedMobs[mobId] : 0;
		}

		[OnError]
		private void OnJsonError(StreamingContext context, ErrorContext errorContext)
		{
			Log.Error("{0}", errorContext.Error.ToString());
		}
	}
}
