using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Snapshot
{
	public sealed class BscWorldRenderingSnapshoter : BscSnapshoter<Object>
	{
		private bool _fog;

		private Color _fogColor;

		private FogMode _fogMode;

		private float _fogStartDistance;

		private float _fogEndDistance;

		private float _fogDensity;

		public BscWorldRenderingSnapshoter()
		{
			TargetGetter = null;
		}

		protected override void OnSnapshot(Object target)
		{
			_fog = RenderSettings.fog;
			_fogColor = RenderSettings.fogColor;
			_fogMode = RenderSettings.fogMode;
			_fogStartDistance = RenderSettings.fogStartDistance;
			_fogEndDistance = RenderSettings.fogEndDistance;
			_fogDensity = RenderSettings.fogDensity;
		}

		protected override void OnApply(Object target)
		{
			RenderSettings.fog = _fog;
			RenderSettings.fogColor = _fogColor;
			RenderSettings.fogMode = _fogMode;
			RenderSettings.fogStartDistance = _fogStartDistance;
			RenderSettings.fogEndDistance = _fogEndDistance;
			RenderSettings.fogDensity = _fogDensity;
		}
	}
}
