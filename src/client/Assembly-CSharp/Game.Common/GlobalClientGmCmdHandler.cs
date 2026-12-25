using Game.Avg;
using Game.Core.Common;
using Game.Core.Common.Global;
using Game.Core.Scene;
using Game.Player.Gm;
using UnityEngine;

namespace Game.Common
{
	[GameGlobal(typeof(GlobalClientGmCmdHandler))]
	public class GlobalClientGmCmdHandler : MonoBehaviour
	{
		private const string _GM_AVG_CMD = "avg";

		private const string _GM_EVT_CMD = "evt";

		private const string _GM_EVT_LIST = "list";

		private const string _GM_LIST_CMD = "list";

		private const string _GM_LIST_LOADING_MINOR = "lminor";

		private const string _GM_PROFILE_CMD = "profile";

		private const string _GM_PROFILE_REPORT = "report";

		private const string _GM_RES_CMD = "res";

		private const string _GM_RES_UNLOAD = "unload";

		private const string _GM_RELOGIN_CMD = "relogin";

		private const string _GM_NOTI_CMD = "noti";

		private const string _GM_DGN_CMD = "dungeon";

		private void Awake()
		{
			SingletonBase<PlayerGm>.Instance.Event.AddNotExistListener(255, OnClientGmCmdEvent);
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerGm>.Instance.Event.RemoveExistListener(255, OnClientGmCmdEvent);
			}
		}

		private void HandleClientAvgGmCmd(params string[] inputs)
		{
			if (inputs.Length >= 1)
			{
				AvgPlayerCtrl AvgCtrl = new GameObject("GMAvgCtrl").AddComponent<AvgPlayerCtrl>();
				AvgCtrl.CBAvgFinish = delegate
				{
					Object.Destroy(AvgCtrl.gameObject);
				};
				if (int.TryParse(inputs[0], out var result))
				{
					AvgPlayCmd cmd = new AvgPlayCmd(result);
					AvgCtrl.IsGMCommand = true;
					AvgCtrl.Play(cmd);
				}
			}
		}

		private void HandleClientEvtGmCmd(params string[] inputs)
		{
			if (inputs.Length >= 1)
			{
				string text = inputs[0];
				if (!text.Equals("list"))
				{
				}
			}
		}

		private void HandleClientLoadingGmCmd(params string[] inputs)
		{
			string text = inputs[0];
			if (text.Equals("lminor"))
			{
				BR.GPanelMgr.LoadingList();
			}
		}

		private void HandleClientProfileGmCmd(params string[] inputs)
		{
			if (inputs.Length >= 1)
			{
				string text = inputs[0];
				if (text.Equals("report") && BR.GSceneMgr.MemoryChecker != null)
				{
					BR.GSceneMgr.MemoryChecker.Report();
				}
			}
		}

		private void HandleClientResGmCmd(params string[] inputs)
		{
			if (inputs.Length >= 1)
			{
				string text = inputs[0];
				if (text.Equals("unload"))
				{
					BR.GResMgr.UnloadUnusedResources();
				}
			}
		}

		private void HandleClientGameGmCmd(params string[] inputs)
		{
			BR.GSceneMgr.SwitchScene("final", showLoading: false);
		}

		private void HandleClientNotiGmCmd(params string[] inputs)
		{
			int result = 10;
			if (inputs.Length == 1)
			{
				int.TryParse(inputs[0], out result);
			}
			BR.GNoti.GMTestNoti(result);
		}

		private void HandleClientDgnCmd(params string[] inputs)
		{
			SingletonBase<SceneManager>.Instance.SwitchScene("dungeon2");
		}

		private void OnClientGmCmdEvent(GmEvent e)
		{
			ClientGmCmdExecEventArgs clientGmCmdExecEventArgs = (ClientGmCmdExecEventArgs)e.EventArgs;
			if (clientGmCmdExecEventArgs.Cmd.Equals("avg"))
			{
				HandleClientAvgGmCmd(clientGmCmdExecEventArgs.Inputs.ToArray());
			}
			else if (clientGmCmdExecEventArgs.Cmd.Equals("evt"))
			{
				HandleClientEvtGmCmd(clientGmCmdExecEventArgs.Inputs.ToArray());
			}
			else if (clientGmCmdExecEventArgs.Cmd.Equals("list"))
			{
				HandleClientLoadingGmCmd(clientGmCmdExecEventArgs.Inputs.ToArray());
			}
			else if (clientGmCmdExecEventArgs.Cmd.Equals("profile"))
			{
				HandleClientProfileGmCmd(clientGmCmdExecEventArgs.Inputs.ToArray());
			}
			else if (clientGmCmdExecEventArgs.Cmd.Equals("res"))
			{
				HandleClientResGmCmd(clientGmCmdExecEventArgs.Inputs.ToArray());
			}
			else if (clientGmCmdExecEventArgs.Cmd.Equals("relogin"))
			{
				HandleClientGameGmCmd(clientGmCmdExecEventArgs.Inputs.ToArray());
			}
			else if (clientGmCmdExecEventArgs.Cmd.Equals("noti"))
			{
				HandleClientNotiGmCmd(clientGmCmdExecEventArgs.Inputs.ToArray());
			}
			else if (clientGmCmdExecEventArgs.Cmd.Equals("dungeon"))
			{
				HandleClientDgnCmd(clientGmCmdExecEventArgs.Inputs.ToArray());
			}
		}
	}
}
