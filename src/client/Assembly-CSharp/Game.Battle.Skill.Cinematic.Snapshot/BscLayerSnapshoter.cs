using System.Collections.Generic;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Snapshot
{
	public sealed class BscLayerSnapshoter : BscSnapshoter<GameObject>
	{
		private Dictionary<int, int> _layers;

		protected override void OnSnapshot(GameObject target)
		{
			_layers = new Dictionary<int, int>();
			target.MapInChildren(delegate(GameObject go)
			{
				_layers[go.GetInstanceID()] = go.layer;
			});
		}

		protected override void OnApply(GameObject target)
		{
			target.MapInChildren(delegate(GameObject go)
			{
				int instanceID = go.GetInstanceID();
				if (_layers.ContainsKey(instanceID))
				{
					go.layer = _layers[instanceID];
				}
			});
		}
	}
}
