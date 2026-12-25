using Game.Core.Common;
using Game.Core.Common.Global;
using Game.Player.Acc;
using Game.Player.Achievement;
using Game.Player.Session;
using Game.Player.Trigger;
using TitanUtil;
using UnityEngine;

namespace Game.Common
{
	[GameGlobal(typeof(GlobalSessionEventHandler))]
	public class GlobalSessionEventHandler : MonoBehaviour
	{
		private LogoutReason _lastLogoutReason = LogoutReason.None;

		private void Awake()
		{
			AddSessionEventListeners();
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				RemoveSessionEventListeners();
			}
		}

		private void OnSessionDisconnectedEvent(SessionEvent e)
		{
			Log.Info("Game session disconnected");
			switch (_lastLogoutReason)
			{
			case LogoutReason.None:
				CommonUtil.ConnectWithoutReturnInit(121);
				break;
			case LogoutReason.SessionIdleTimeout:
				CommonUtil.ConnectWithoutReturnInit(115);
				break;
			case LogoutReason.ServerNotBootedYet:
				CommonUtil.ShowErrorMsgAndReturnInit(112);
				break;
			case LogoutReason.ServerInShutdown:
				CommonUtil.ShowErrorMsgAndReturnInit(113);
				break;
			case LogoutReason.PlayerLimitExceeded:
				CommonUtil.ShowErrorMsgAndReturnInit(103);
				break;
			case LogoutReason.AccNotYetEnabled:
				CommonUtil.ShowErrorMsgAndReturnInit(114);
				break;
			case LogoutReason.AccBanned:
				CommonUtil.ShowErrorMsgAndReturnInit(117);
				break;
			case LogoutReason.AccKicked:
				CommonUtil.ShowErrorMsgAndReturnInit(116);
				break;
			default:
			{
				string[] array = new string[1];
				int lastLogoutReason = (int)_lastLogoutReason;
				array[0] = lastLogoutReason.ToString();
				UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(array);
				CommonUtil.ShowErrorMsgAndReturnInit(111, unitSettingOption);
				break;
			}
			case LogoutReason.NormalLogout:
				break;
			}
			_lastLogoutReason = LogoutReason.None;
		}

		private void OnSessionLoggedOutEvent(SessionEvent e)
		{
			SessionLoggedOutEventArgs sessionLoggedOutEventArgs = (SessionLoggedOutEventArgs)e.EventArgs;
			Log.Info("Game session logged out (reason: {0})", sessionLoggedOutEventArgs.Reason);
			_lastLogoutReason = sessionLoggedOutEventArgs.Reason;
		}

		private void OnSessionConcurrentEvent(SessionEvent e)
		{
			Log.Info("Concurrent game session detected");
			SingletonBase<PlayerAcc>.Instance.Concurrent = true;
			CommonUtil.ShowErrorMsgAndReturnInit(122);
		}

		private void OnSessionTooManyHeartbeatsLostEvent(SessionEvent e)
		{
			Log.Info("Too many game session heartbeats lost");
			CommonUtil.ShowErrorMsgAndReturnInit(123);
		}

		private void OnReconnectDo(SessionEvent e)
		{
			if ((bool)SingletonBase<PlayerAchievement>.FInstanced)
			{
				SingletonBase<PlayerAchievement>.FInstanced.ResetAllSendFlags();
			}
			if ((bool)SingletonBase<PlayerTrigger>.FInstanced)
			{
				SingletonBase<PlayerTrigger>.FInstanced.ResendAllPendingTriggers();
			}
		}

		private void AddSessionEventListeners()
		{
			PlayerSession instance = SingletonBase<PlayerSession>.Instance;
			instance.Event.AddNotExistListener(1, OnSessionDisconnectedEvent);
			instance.Event.AddNotExistListener(3, OnSessionLoggedOutEvent);
			instance.Event.AddNotExistListener(4, OnSessionConcurrentEvent);
			instance.Event.AddNotExistListener(5, OnSessionTooManyHeartbeatsLostEvent);
			instance.Event.AddNotExistListener(9, OnReconnectDo);
		}

		private void RemoveSessionEventListeners()
		{
			PlayerSession instance = SingletonBase<PlayerSession>.Instance;
			instance.Event.RemoveExistListener(1, OnSessionDisconnectedEvent);
			instance.Event.RemoveExistListener(3, OnSessionLoggedOutEvent);
			instance.Event.RemoveExistListener(4, OnSessionConcurrentEvent);
			instance.Event.RemoveExistListener(5, OnSessionTooManyHeartbeatsLostEvent);
			instance.Event.RemoveExistListener(9, OnReconnectDo);
		}
	}
}
