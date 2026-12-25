using System.Collections.Generic;
using Game.Avg;
using Game.Core.Common;
using Game.Core.Common.Global;
using Game.Design;
using Game.Player.Currency;
using Game.Player.Dungeon;
using Game.Player.Gm;
using Game.Player.Trigger;
using Game.Player.Trigger.Action;
using UnityEngine;

namespace Dungeon2
{
	[GameGlobal(typeof(DungeonGlobalComponent))]
	public class DungeonGlobalComponent : MonoBehaviour
	{
		private void Awake()
		{
			SingletonBase<PlayerGm>.Instance.Event.AddListener(2, OnRecvGmCmd);
			SingletonBase<PlayerTrigger>.Instance.Event.AddListener(1, OnTrigger);
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerGm>.Instance.Event.RemoveListener(2, OnRecvGmCmd);
				SingletonBase<PlayerTrigger>.Instance.Event.RemoveListener(1, OnTrigger);
			}
		}

		private void OnRecvGmCmd(GmEvent obj)
		{
			ServerGmCmdRecvEventArgs serverGmCmdRecvEventArgs = obj.EventArgs as ServerGmCmdRecvEventArgs;
			if (!(serverGmCmdRecvEventArgs.Cmd == "dgn"))
			{
				return;
			}
			Debug.Log("on dungeon recv cmd");
			if (!serverGmCmdRecvEventArgs.Success)
			{
				Debug.Log("gm cmd Execute fail");
				return;
			}
			int result2;
			switch (serverGmCmdRecvEventArgs.Inputs[0])
			{
			case "enter":
			{
				int.TryParse(serverGmCmdRecvEventArgs.Inputs[1], out result2);
				int.TryParse(serverGmCmdRecvEventArgs.Inputs[2], out var result3);
				if (result2 == 0 || result3 == 0)
				{
					Debug.Log($"input the wrong type id, {result2}, {result2}");
				}
				else
				{
					SingletonBase<PlayerDungeon>.Instance.EnterGame(result2, result3);
				}
				break;
			}
			case "next":
				PlayerDungeon.CheckGoToNextFloor();
				break;
			case "list":
				int.TryParse(serverGmCmdRecvEventArgs.Inputs[1], out result2);
				SingletonBase<PlayerDungeon>.Instance.GetInstanceList(result2);
				break;
			case "interact":
			{
				int.TryParse(serverGmCmdRecvEventArgs.Inputs[1], out var result);
				SingletonBase<PlayerDungeon>.Instance.Interact(0, 0, result, serverGmCmdRecvEventArgs.Inputs[2]);
				break;
			}
			}
		}

		private void OnTrigger(TriggerEvent evt)
		{
			TriggerTriggeredEventArgs triggerTriggeredEventArgs = (TriggerTriggeredEventArgs)evt.EventArgs;
			int id = triggerTriggeredEventArgs.Id;
			R_DesignTriggerForm triggerForm = RTDesignUtil.TriggerForm;
			ITriggerAction[] actions;
			if (triggerForm.HasAction(id, 8272))
			{
				actions = triggerForm.GetActions(id, 8272);
				if (actions != null && actions.Length > 0)
				{
					EnterDungeonAction enterDungeonAction = (EnterDungeonAction)actions[0];
					SingletonBase<PlayerDungeon>.Instance.EnterGame(enterDungeonAction.InstanceId, enterDungeonAction.SectionId);
				}
			}
			if ((triggerForm.HasAction(id, 8277) || triggerForm.HasAction(id, 8280)) && SingletonBase<PlayerDungeon>.Instance.IsInGame && !SingletonBase<PlayerDungeon>.Instance.NewSectionFloorInfo.InvokeByInteract)
			{
				PlayerDungeon.CheckGoToNextFloor();
			}
			if (triggerForm.HasAction(id, 8209) && SingletonBase<PlayerDungeon>.Instance.IsInGame && SingletonBase<DungeonManager>.Instance.CheckMainPanelExist())
			{
				actions = triggerForm.GetActions(id, 8209);
				if (actions != null && actions.Length > 0)
				{
					OpenGiftboxAction openGiftboxAction = (OpenGiftboxAction)actions[0];
					int id2 = openGiftboxAction.Id;
					R_DesignGiftboxRow row = RTDesignUtil.GiftboxForm.GetRow(id2);
					Dictionary<CurrencyType, int> currency = row.Currency;
					Dictionary<int, int> items = row.Items;
					DungeonMessageLog log;
					using (Dictionary<CurrencyType, int>.KeyCollection.Enumerator enumerator = currency.Keys.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							log = new DungeonMessageLog(6, 680009, enumerator.Current, currency[enumerator.Current]);
							SingletonBase<DungeonManager>.Instance.AddInstantLog(log);
						}
					}
					using (Dictionary<int, int>.KeyCollection.Enumerator enumerator2 = items.Keys.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							log = new DungeonMessageLog(3, 680009, enumerator2.Current, items[enumerator2.Current]);
							SingletonBase<DungeonManager>.Instance.AddInstantLog(log);
						}
					}
				}
			}
			if (!SingletonBase<PlayerDungeon>.Instance.IsInGame || !triggerForm.HasAction(id, 61440))
			{
				return;
			}
			actions = triggerForm.GetActions(id, 61440);
			AvgPlayerCtrl avgCtrl = SingletonBase<DungeonManager>.Instance.AvgCtrl;
			if (actions != null && actions.Length == 0)
			{
				actions = null;
				if (!avgCtrl.IsPlaying)
				{
					avgCtrl.Close();
				}
			}
			if (actions != null && actions.Length > 0)
			{
				for (int i = 0; i < actions.Length; i++)
				{
					ShowAvgAction showAvgAction = actions[i] as ShowAvgAction;
					AvgPlayCmd cmd = new AvgPlayCmd(showAvgAction.Id);
					avgCtrl.Play(cmd);
				}
			}
		}
	}
}
