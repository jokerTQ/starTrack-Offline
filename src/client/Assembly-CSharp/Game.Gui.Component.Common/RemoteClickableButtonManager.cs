#define LOG_DEBUG
using System;
using System.Collections.Generic;
using BiliSdk;
using Defines;
using Game.BiliSdk;
using Game.Common;
using Game.Common.Clickable;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Player.Quest;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class RemoteClickableButtonManager : SingletonBase<RemoteClickableButtonManager>
	{
		private const int InTutorial = 100020025;

		private List<RemoteClickableButton> _buttonQueue = new List<RemoteClickableButton>();

		private Dictionary<int, List<IClickableSpecialCase>> _specialCases = new Dictionary<int, List<IClickableSpecialCase>>();

		private RemoteClickableButton _button;

		public static List<int> EscNoWorkQuestIDs;

		private Quest _quest;

		internal void RegisterButton(RemoteClickableButton button)
		{
			_buttonQueue.Add(button);
		}

		internal void DeregisterButton(RemoteClickableButton button)
		{
			_buttonQueue.Remove(button);
		}

		private void Awake()
		{
			ScanSpecialCaseChecker();
		}

		private void Update()
		{
			if (!Input.GetKeyUp(KeyCode.Escape))
			{
				return;
			}
			if (BR.GCorePanelMgr.GetTopPanelName(PanelGroup.GameTopUI) == "panel_sysmsg")
			{
				if (ScanClickableButton(out _button))
				{
					_button.Click();
				}
			}
			else if (EscNoWorkQuestIDs != null && HasNoWorkQuestPending())
			{
				BR.GSceneMgr.ShowConfirmMsg(100020025, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			else if (ScanClickableButton(out _button))
			{
				_button.Click();
			}
			else if (!(BR.GSceneMgr.GetCurSceneName() == "init") && !BR.GCorePanelMgr.GetAllActivePanelNames().Contains("panel_gacha") && !(BR.GSceneMgr.GetCurSubSceneName() == "airship"))
			{
				if (PlatformGame.game().GameSdkType != GameSdkType.BiliUO)
				{
					BR.GSceneMgr.ShowConfirmCacelMsg(107, (Action<UnitSettingOption[]>)QuitGame, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				}
				else
				{
					BiliApis.Exit();
				}
			}
		}

		private bool HasSpecialCase(int buttonId)
		{
			if (!_specialCases.ContainsKey(buttonId))
			{
				return false;
			}
			List<IClickableSpecialCase> list = _specialCases[buttonId];
			for (int i = 0; i < list.Count; i++)
			{
				IClickableSpecialCase clickableSpecialCase = list[i];
				if (clickableSpecialCase.IsSpecialCase())
				{
					Log.Debug("has specialcase");
					return true;
				}
			}
			return false;
		}

		private bool ScanClickableButton(out RemoteClickableButton button)
		{
			button = null;
			for (int num = _buttonQueue.Count - 1; num >= 0; num--)
			{
				if (_buttonQueue[num].IsClickable)
				{
					button = _buttonQueue[num];
					return true;
				}
			}
			return false;
		}

		private void ScanSpecialCaseChecker()
		{
			List<RTRemoteClickBtnInfo> s_RemoteBtnAttrs = ScanUtil_AutoGen.S_RemoteBtnAttrs;
			for (int i = 0; i < s_RemoteBtnAttrs.Count; i++)
			{
				int iButtonId = s_RemoteBtnAttrs[i].iButtonId;
				Type cBtnClass = s_RemoteBtnAttrs[i].cBtnClass;
				IClickableSpecialCase item = (IClickableSpecialCase)Activator.CreateInstance(cBtnClass);
				if (!_specialCases.ContainsKey(iButtonId))
				{
					_specialCases.Add(iButtonId, new List<IClickableSpecialCase>());
				}
				_specialCases[iButtonId].Add(item);
			}
		}

		private bool HasNoWorkQuestPending()
		{
			_quest = null;
			for (int num = EscNoWorkQuestIDs.Count - 1; num > 0; num--)
			{
				_quest = SingletonBase<PlayerQuest>.Instance.GetQuest(EscNoWorkQuestIDs[num], bThrowErr: false);
				if (_quest != null)
				{
					if (_quest.Status == QuestStatus.Completed)
					{
						EscNoWorkQuestIDs.Remove(_quest.Id);
					}
					else if (_quest.Status == QuestStatus.Pending)
					{
						return true;
					}
				}
			}
			return false;
		}

		private void QuitGame(UnitSettingOption[] unitSettingOption = null)
		{
			Application.Quit();
		}
	}
}
