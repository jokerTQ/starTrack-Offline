using UnityEngine;

namespace Game.Core.Res
{
	public class ResAgentCmd<T> : ResAgentCmdBase where T : Object
	{
		public new T Res
		{
			get
			{
				return (T)base.Res;
			}
			set
			{
				base.Res = value;
			}
		}

		public ResAgentCmd()
		{
		}

		public ResAgentCmd(int tryMaxLimit, bool acceptFailure)
			: base(tryMaxLimit, acceptFailure)
		{
		}

		protected override void OnSuccess()
		{
		}

		protected override ResOpBase OnExecute()
		{
			return BR.GResMgr.Acquire<T>(base.Spec, base.Options);
		}
	}
}
