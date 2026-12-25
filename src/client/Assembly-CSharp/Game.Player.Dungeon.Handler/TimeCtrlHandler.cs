#define LOG_DEBUG
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Scene;
using Game.Design;
using TitanUtil;

namespace Game.Player.Dungeon.Handler
{
	public class TimeCtrlHandler : IRpcHandler
	{
		public void Handle(int cmd, List<int> intargs, List<string> strargs)
		{
			Log.Debug("receive dungeon server rpc:{0} ; {1} ; {2}", cmd, IListExtension.ToString(intargs), IListExtension.ToString(strargs));
			switch (intargs[0])
			{
			case 1:
				AskConfirm(intargs, strargs);
				break;
			case 2:
				LaunchTimer(intargs);
				break;
			case 3:
				StopTimer(intargs);
				break;
			case 4:
				LaunchTimer(intargs);
				break;
			case 5:
				ReconnectConfirm(intargs);
				break;
			case 6:
				ClearTimer();
				break;
			case 7:
				SyncTime(intargs);
				break;
			}
		}

		private void AskConfirm(List<int> intargs, List<string> strargs)
		{
			int num = intargs[1];
			int iRowId = intargs[2];
			R_DesignDgnTimeSettingRow row = SingletonBase<RTDesignManager>.Instance.GetBinForm<R_DesignDgnTimeSettingForm>().GetRow(iRowId);
			if (row.NeedToConfirm == 2)
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(row.ConfirmMsgId, Confirm, Cancel, UnitSettingOption.ParamInt(num));
			}
			else
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(row.ConfirmMsgId, Confirm, UnitSettingOption.ParamInt(num));
			}
		}

		private void Confirm(UnitSettingOption[] opts)
		{
			SendRpc(isComfirm: true, opts);
		}

		private void Cancel(UnitSettingOption[] opts)
		{
			SendRpc(isComfirm: false, opts);
		}

		private void SendRpc(bool isComfirm, UnitSettingOption[] opts)
		{
			ParamUnitSettingOption<int> paramUnitSettingOption = UnitSettingOption.FindOption(opts, "int_param") as ParamUnitSettingOption<int>;
			int item = paramUnitSettingOption.paramLists[0];
			SingletonBase<PlayerDungeon>.Instance.SendTimeCtrlRpc(257, new List<int> { item }, new List<string> { (!isComfirm) ? "0" : "1" });
		}

		private void LaunchTimer(List<int> intargs)
		{
		}

		private void StopTimer(List<int> intargs)
		{
		}

		private void ReconnectConfirm(List<int> intargs)
		{
		}

		private void ClearTimer()
		{
		}

		private void SyncTime(List<int> intargs)
		{
		}
	}
}
