using System;
using System.Collections.Generic;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Common.Global;
using Game.Core.Conf;
using Game.Design;
using Game.Player.Trigger;
using Game.Player.Trigger.Action;
using UnityEngine;

namespace Game.Common
{
	[GameGlobal(typeof(GlobalShowSysMsgHandler))]
	public class GlobalShowSysMsgHandler : MonoBehaviour
	{
		private class TriggerSysMsgActionRegister
		{
			private Dictionary<int, Action<UnitSettingOption[]>> _lookups = new Dictionary<int, Action<UnitSettingOption[]>>();

			public void Register(SysMsgActRegister id, Action<UnitSettingOption[]> act)
			{
				if (!_lookups.ContainsKey((int)id))
				{
					_lookups.Add((int)id, act);
				}
			}

			public Action<UnitSettingOption[]> GetAction(int actId)
			{
				Action<UnitSettingOption[]> value = null;
				_lookups.TryGetValue(actId, out value);
				return value;
			}
		}

		private TriggerSysMsgActionRegister _triggerSysMshActRegister;

		private void Awake()
		{
			_triggerSysMshActRegister = new TriggerSysMsgActionRegister();
			RegisterAction();
			SingletonBase<PlayerTrigger>.Instance.Event.AddNotExistListener(1, OnTriggerTriggeredEvent);
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerTrigger>.Instance.Event.RemoveExistListener(1, OnTriggerTriggeredEvent);
			}
		}

		private void RegisterAction()
		{
			_triggerSysMshActRegister.Register(SysMsgActRegister.ShowApPanelAct, ShowApPanel);
			_triggerSysMshActRegister.Register(SysMsgActRegister.GoDownloadPatchAct, GoDownloadPatch);
		}

		private void ShowApPanel(UnitSettingOption[] obj)
		{
			CommonUtil.ShowApPanel();
		}

		private void GoDownloadPatch(UnitSettingOption[] obj)
		{
			if (!ClientPrefs.DOWNLOAD_VERSION_SETTING.PassNewbieBattle && !ClientPrefs.DOWNLOAD_VERSION_SETTING.EverDownloadAllPatch)
			{
				ConfigPatch config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigPatch>();
				if (config.DownloadAllPatch)
				{
					ClientPrefs.DOWNLOAD_VERSION_SETTING.PassNewbieBattle = true;
					CommonUtil.RestartGame();
				}
			}
		}

		private void OnTriggerTriggeredEvent(TriggerEvent e)
		{
			TriggerTriggeredEventArgs triggerTriggeredEventArgs = (TriggerTriggeredEventArgs)e.EventArgs;
			ITriggerAction[] actions = RTDesignUtil.TriggerForm.GetActions(triggerTriggeredEventArgs.Id, 61443);
			if (actions != null)
			{
				foreach (ITriggerAction triggerAction in actions)
				{
					SysMsgAction a = (SysMsgAction)triggerAction;
					LaunchAction(a);
				}
			}
		}

		private bool CheckCondition(SysMsgAction a)
		{
			if (!CheckShowDownloadAllPatchMsg(a))
			{
				return false;
			}
			return true;
		}

		private bool CheckShowDownloadAllPatchMsg(SysMsgAction a)
		{
			if (a.ConfirmActId == 2)
			{
				if (ClientPrefs.DOWNLOAD_VERSION_SETTING.PassNewbieBattle)
				{
					return false;
				}
				if (ClientPrefs.DOWNLOAD_VERSION_SETTING.EverDownloadAllPatch)
				{
					return false;
				}
			}
			return true;
		}

		private void LaunchAction(SysMsgAction a)
		{
			if (CheckCondition(a))
			{
				if (a.Type == 0)
				{
					BR.GSceneMgr.ShowConfirmMsg(a.MsgId, GetMethodAction(a.ConfirmActId));
				}
				else if (a.Type == 1)
				{
					BR.GSceneMgr.ShowConfirmCacelMsg(a.MsgId, GetMethodAction(a.ConfirmActId), GetMethodAction(a.CancelActId));
				}
			}
		}

		private Action<UnitSettingOption[]> GetMethodAction(int actionId)
		{
			return _triggerSysMshActRegister.GetAction(actionId);
		}
	}
}
