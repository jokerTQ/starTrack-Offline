using Game.Core.Common;
using Game.Core.Common.Global;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Player.Trigger;
using Game.Player.Trigger.Action;
using UnityEngine;

namespace Game.Common
{
	[GameGlobal(typeof(GlobalPanelLauncher))]
	public class GlobalPanelLauncher : MonoBehaviour
	{
		private void Awake()
		{
			SingletonBase<PlayerTrigger>.Instance.Event.AddNotExistListener(1, OnTriggerTriggeredEvent);
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerTrigger>.Instance.Event.RemoveExistListener(1, OnTriggerTriggeredEvent);
			}
		}

		private void OnTriggerTriggeredEvent(TriggerEvent e)
		{
			if (BR.GSceneMgr.GetCurSceneName() == "exploration")
			{
				return;
			}
			TriggerTriggeredEventArgs triggerTriggeredEventArgs = (TriggerTriggeredEventArgs)e.EventArgs;
			ITriggerAction[] actions = RTDesignUtil.TriggerForm.GetActions(triggerTriggeredEventArgs.Id, 61441);
			if (actions != null)
			{
				foreach (ITriggerAction triggerAction in actions)
				{
					ShowPanelAction showPanelAction = (ShowPanelAction)triggerAction;
					BR.GCorePanelMgr.LaunchPanel(showPanelAction.Name, PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, showPanelAction.Params);
				}
			}
		}
	}
}
