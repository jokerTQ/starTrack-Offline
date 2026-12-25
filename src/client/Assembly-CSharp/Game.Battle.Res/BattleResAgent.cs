using System;
using System.Collections.Generic;
using Game.Common;
using Game.Common.StatusFx;
using Game.Core.Res;
using Game.Res;
using MovementEffects;
using TitanUtil;

namespace Game.Battle.Res
{
	public class BattleResAgent : ResAgent
	{
		private Action<float> OnProgressHandle;

		protected override string LibraryName => "bat_library";

		private float FxProgress => StatusFxUtil.HasConf ? 1 : 0;

		public void ExecuteAllBattleCmd(Action<float> action, float interval = 0f)
		{
			OnProgressHandle = action;
			ResetProgress();
			ExecuteAllCmd(interval);
			Timing.RunCoroutine(ProgressHandle(), GetInstanceID(), "BattleResAgent.ExecuteAllBattleCmd");
		}

		public override void ReleaseAllRes()
		{
			base.ReleaseAllRes();
		}

		protected override void OnAwake()
		{
			base.OnAwake();
		}

		protected override void OnAgentDestroy()
		{
			OnProgressHandle = null;
			base.OnAgentDestroy();
		}

		protected override void OnComplete()
		{
			base.OnComplete();
			BR.gLogRuntimeEnd("BattleResManager.PrepareBattle()");
		}

		protected override void OnUncomplete(List<ResAgentCmdBase> failureCmds)
		{
			for (int i = 0; i < failureCmds.Count; i++)
			{
				Log.Error("{0}", failureCmds[i].Exception.Message);
			}
			CommonUtil.ShowErrorMsgAndReturnInit(124);
		}

		private float GetBattleRessProgress()
		{
			float num = base.Progress * 0.4f;
			if (base.HasShared)
			{
				num += base.SharedsProgress * 0.5f;
			}
			return num + FxProgress * 0.1f;
		}

		private IEnumerator<float> ProgressHandle()
		{
			while (base.IsAgentExecuting || base.IsAnySharedExecuting || !StatusFxUtil.HasConf)
			{
				OnProgressHandle(GetBattleRessProgress());
				yield return Timing.WaitForOneFrame;
			}
			OnProgressHandle(1f);
		}
	}
}
