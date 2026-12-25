using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Common;
using Game.Battle.Skill.Cinematic.Util;
using Game.Common.Effect;
using Game.Core.Extension;
using Game.Core.Util;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscFxMaskTimeline : BscTimeline
	{
		private FXMask _mask;

		private BscColorTweener _colorTweener;

		public override bool AutoRollbackSupport => false;

		public override bool ConcurrencySupport => false;

		public BscTweenableColor[] Colors { get; set; }

		public BscFxMaskTimeline(BscFxMaskTimelineData data = null)
			: base(BscTimelineType.FxMask, data)
		{
			_mask = null;
			_colorTweener = null;
			Colors = ((!(data != null) || data.Colors == null) ? new BscTweenableColor[0] : data.Colors.ToCloneArray());
		}

		public new FXMask GetAffectedTarget()
		{
			FXMask fXMask = BscUtil.TryGetComponent<FXMask>(base.GetAffectedTarget());
			if (fXMask == null)
			{
				Log.Warn("No '{0}' component found at target '{1}'", typeof(FXMask).Name, base.ParentTrack.AffectedTargetUid);
			}
			return fXMask;
		}

		protected override void OnTimelineReset()
		{
			if (_mask != null)
			{
				_mask.HideMask();
				_mask.showObject = new GameObject[0];
			}
			_mask = null;
		}

		protected override void OnTimelineEnter()
		{
			_mask = GetAffectedTarget();
			if (!(_mask == null))
			{
				List<GameObject> allPooledGameObjects = base.ParentRuntime.GetAllPooledGameObjects();
				allPooledGameObjects = GameObjectUtil.FindRootGameObjects(allPooledGameObjects);
				_mask.gameObject.SetGoActive(bActive: true);
				_mask.showObject = allPooledGameObjects.ToArray();
				_mask.ShowMask();
				_colorTweener = new BscColorTweener(Colors);
			}
		}

		protected override void OnTimelineTick()
		{
			if (!(_mask == null) && _mask.renderer != null && _mask.renderer.material != null)
			{
				_mask.SetColor(_colorTweener.Tween(base.NormalizedTime));
			}
		}

		protected override void OnTimelineLeave()
		{
			if (!(_mask == null))
			{
				_mask.gameObject.SetGoActive(bActive: false);
			}
		}

		protected override BscTimelineData OnSerialize()
		{
			BscFxMaskTimelineData bscFxMaskTimelineData = ScriptableObject.CreateInstance<BscFxMaskTimelineData>();
			bscFxMaskTimelineData.Colors = Colors.ToCloneArray();
			return bscFxMaskTimelineData;
		}
	}
}
