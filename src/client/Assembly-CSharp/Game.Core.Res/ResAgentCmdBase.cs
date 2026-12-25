using Game.Core.Common;
using UnityEngine;

namespace Game.Core.Res
{
	public abstract class ResAgentCmdBase
	{
		public IResSpec Spec { get; set; }

		public ResAcquireOptions Options { get; set; }

		public int TryMaxLimit { get; private set; }

		public bool AcceptFailure { get; private set; }

		public ExceptionBase Exception { get; set; }

		public Object Res { get; set; }

		public ResAgentCmdBase()
		{
			Options = ResAcquireOptions.None;
			TryMaxLimit = 3;
			AcceptFailure = true;
		}

		public ResAgentCmdBase(int tryMaxLimit, bool acceptFailure)
		{
			Options = ResAcquireOptions.None;
			TryMaxLimit = Mathf.Max(0, tryMaxLimit);
			AcceptFailure = acceptFailure;
		}

		public ResOpBase Execute()
		{
			return OnExecute();
		}

		public void Success()
		{
			OnSuccess();
		}

		protected virtual ResOpBase OnExecute()
		{
			return BR.GResMgr.Acquire<Object>(Spec, Options);
		}

		protected abstract void OnSuccess();
	}
}
