using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Snapshot;
using Game.Battle.Skill.Cinematic.Util;
using Game.Core.Extension;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscLayerTimeline : BscTimeline
	{
		private GameObject _go;

		public override bool AutoRollbackSupport => true;

		public override bool ConcurrencySupport => false;

		public int Layer { get; set; }

		public BscLayerTimeline(BscLayerTimelineData data = null)
			: base(BscTimelineType.Layer, data)
		{
			_go = null;
			Layer = ((data != null) ? data.Layer : 0);
		}

		public new GameObject GetAffectedTarget()
		{
			GameObject gameObject = BscUtil.TryGetGameObject(base.GetAffectedTarget());
			if (gameObject == null)
			{
				Log.Warn("Target '{0}' is not a '{1}'", base.ParentTrack.AffectedTargetUid, typeof(GameObject).Name);
			}
			return gameObject;
		}

		public override IList<IBscSnapshoter> GetRollbackSnapshoters()
		{
			return new IBscSnapshoter[1]
			{
				new BscLayerSnapshoter()
			};
		}

		protected override void OnTimelineReset()
		{
			_go = null;
		}

		protected override void OnTimelineEnter()
		{
			_go = GetAffectedTarget();
			if (!(_go == null))
			{
				_go.MapInChildren(delegate(GameObject go)
				{
					go.layer = Layer;
				});
			}
		}

		protected override BscTimelineData OnSerialize()
		{
			BscLayerTimelineData bscLayerTimelineData = ScriptableObject.CreateInstance<BscLayerTimelineData>();
			bscLayerTimelineData.Layer = Layer;
			return bscLayerTimelineData;
		}
	}
}
