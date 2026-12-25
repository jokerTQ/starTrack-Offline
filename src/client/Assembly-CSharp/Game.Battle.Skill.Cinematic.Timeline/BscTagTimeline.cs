using Game.Battle.Skill.Cinematic.Runtime;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscTagTimeline : BscTimeline
	{
		public override bool AutoRollbackSupport => false;

		public override bool ConcurrencySupport => false;

		public BscTagKind Tag { get; set; }

		public BscTagTimeline(BscTagTimelineData data = null)
			: base(BscTimelineType.Tag, data)
		{
			Tag = ((data != null) ? data.Tag : BscTagKind.None);
		}

		protected override void OnTimelineEnter()
		{
			if (Tag != 0)
			{
				TagDetectedEventArgs tagDetectedEventArgs = new TagDetectedEventArgs();
				tagDetectedEventArgs.Tag = Tag;
				tagDetectedEventArgs.Data = CreateTagData(Tag);
				base.ParentRuntime.Event.Dispatch(18, new BscRuntimeEvent(tagDetectedEventArgs));
			}
		}

		protected override BscTimelineData OnSerialize()
		{
			BscTagTimelineData bscTagTimelineData = ScriptableObject.CreateInstance<BscTagTimelineData>();
			bscTagTimelineData.Tag = Tag;
			return bscTagTimelineData;
		}

		private BscTagData CreateTagData(BscTagKind tag)
		{
			if (tag != 0 && tag == BscTagKind.SkillEnd)
			{
				return new BscSkillEndTagData();
			}
			return null;
		}
	}
}
