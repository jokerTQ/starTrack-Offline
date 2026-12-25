using Game.Battle.Skill.Cinematic;
using Game.Core.Res;
using Game.Core.Util;
using UnityEngine;

namespace Game.Battle.Res.Skill
{
	public class SkillResCmd : ResAgentCmdBase
	{
		private Transform _tempLocation;

		public new BscDirector Res
		{
			get
			{
				return (BscDirector)base.Res;
			}
			set
			{
				base.Res = value;
			}
		}

		public new BscLoadOptions Options { get; set; }

		public SkillResCmd(string skillName, Transform tempLocation, float interval = 0f)
			: base(0, acceptFailure: false)
		{
			base.Spec = GetSpec(skillName, interval);
			Options = BscLoadOptions.None;
			_tempLocation = tempLocation;
		}

		public SkillResCmd(string skillName, Transform tempLocation, int tryMaxLimit, bool acceptFailure, float interval = 0f)
			: base(tryMaxLimit, acceptFailure)
		{
			base.Spec = GetSpec(skillName, interval);
			Options = BscLoadOptions.None;
			_tempLocation = tempLocation;
		}

		public SkillResSpec GetSpec(string skillName, float interval)
		{
			return new SkillResSpec(skillName, interval);
		}

		protected override ResOpBase OnExecute()
		{
			return Acquire(base.Spec, Options);
		}

		protected override void OnSuccess()
		{
			Res.transform.position = Vector3.zero;
		}

		private ResOpBase Acquire(IResSpec spec, BscLoadOptions options)
		{
			SkillResOp skillResOp = BR.GAsyncOpMgr.CreateManagedAsyncOp<SkillResOp>(spec.GetLoadingTimeout(), new object[0]);
			skillResOp.WarningThreshold = spec.GetLoadingWarningThreshold();
			if (skillResOp.Error == null)
			{
				BscDirector bscDirector = GameObjectUtil.CreateAndAddComponent<BscDirector>();
				bscDirector.transform.parent = _tempLocation;
				skillResOp.Execute(spec, options, bscDirector);
			}
			return skillResOp;
		}
	}
}
