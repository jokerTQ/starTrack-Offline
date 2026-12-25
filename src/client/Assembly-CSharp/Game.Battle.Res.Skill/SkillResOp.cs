using Defines;
using Game.Battle.Skill.Cinematic;
using Game.Core.Res;
using UnityEngine;

namespace Game.Battle.Res.Skill
{
	public class SkillResOp : ResOpBase
	{
		private BscDirector director;

		public new BscDirector ResObj => base.ResObj as BscDirector;

		public SkillResOp(ulong id, float timeout)
			: base(id, timeout)
		{
		}

		protected override void OnExecute(params object[] args)
		{
			SkillResSpec skillResSpec = (SkillResSpec)args[0];
			BscLoadOptions options = (BscLoadOptions)(int)args[1];
			director = (BscDirector)args[2];
			base.ResSpec = skillResSpec;
			bool flag = false;
			if (BR.EfficacyPolicy != E_LvHighLow.High)
			{
				director.RecLoadInfo(skillResSpec.GetUid(), skillResSpec.GetInterval(), options, OnLoaded, OnLoadFailed);
				OnLoaded();
				flag = true;
			}
			if (!flag)
			{
				director.Load(new BscLoadCmd
				{
					SkillName = skillResSpec.GetUid(),
					Interval = skillResSpec.GetInterval(),
					Options = options,
					OnLoaded = OnLoaded,
					OnLoadFailed = OnLoadFailed
				});
			}
		}

		private void OnLoaded()
		{
			Done(director, null);
		}

		private void OnLoadFailed(BscException e)
		{
			Done(null, e);
			if (director != null)
			{
				Object.Destroy(director.gameObject);
			}
		}
	}
}
