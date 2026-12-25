using Game.Core.Common;
using Game.Core.Common.Global;
using Game.Design;
using Game.Player.Trigger;
using Game.Player.Trigger.Action;
using UnityEngine;

namespace Game.Common
{
	[GameGlobal(typeof(GlobalOpenUrlhandler))]
	public class GlobalOpenUrlhandler : MonoBehaviour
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
			TriggerTriggeredEventArgs triggerTriggeredEventArgs = (TriggerTriggeredEventArgs)e.EventArgs;
			ITriggerAction[] actions = RTDesignUtil.TriggerForm.GetActions(triggerTriggeredEventArgs.Id, 8368);
			if (actions != null)
			{
				foreach (ITriggerAction triggerAction in actions)
				{
					OpenUrlAction openUrlAction = (OpenUrlAction)triggerAction;
					CommonUtil.ShowRedirectMsg(openUrlAction.Name);
				}
			}
		}
	}
}
