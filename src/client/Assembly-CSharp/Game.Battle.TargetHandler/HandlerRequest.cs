using System;
using System.Collections.Generic;
using Game.Battle.Cameras;
using Game.Battle.Map;
using Game.Battle.Role;
using Game.Battle.SelectStrategy;
using Game.Battle.TargetHandler.Handler;
using UnityEngine;

namespace Game.Battle.TargetHandler
{
	public class HandlerRequest : IDisposable
	{
		public EnBCState EnCamera { get; set; }

		public Transform CameraTarget { get; set; }

		public float Delay { get; set; }

		public float Rng { get; set; }

		public MapTile CurrTile { get; set; }

		public List<BattleUnit> CastTargets { get; set; }

		public Action BeganSendRPC { get; set; }

		public Action OnHandleCB { get; set; }

		public Action OnRPCEndCB { get; set; }

		public bool DeathChange => CastTargets != null;

		public bool WatchMode { get; set; }

		public SelectAnswer Answer { get; set; }

		public AttackData AttackData { get; set; }

		public RPCType RPCType { get; set; }

		public void Dispose()
		{
			CameraTarget = null;
		}
	}
}
