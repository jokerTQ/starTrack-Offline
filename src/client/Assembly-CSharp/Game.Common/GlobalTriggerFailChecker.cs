using Game.Core.Common;
using Game.Core.Common.Global;
using Game.Design;
using Game.Player.Trigger;
using UnityEngine;

namespace Game.Common
{
	[GameGlobal(typeof(GlobalTriggerFailChecker))]
	public class GlobalTriggerFailChecker : MonoBehaviour
	{
		private void Awake()
		{
			SingletonBase<PlayerTrigger>.Instance.Event.AddNotExistListener(2, OnTriggerFailedEvent);
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerTrigger>.Instance.Event.RemoveExistListener(2, OnTriggerFailedEvent);
			}
		}

		private void OnTriggerFailedEvent(TriggerEvent e)
		{
			TriggerFailedEventArgs triggerFailedEventArgs = (TriggerFailedEventArgs)e.EventArgs;
			int triggerFailTriggerId = RTDesignUtil.TriggerForm.GetTriggerFailTriggerId(triggerFailedEventArgs.Id);
			if (triggerFailTriggerId != 0)
			{
				SingletonBase<PlayerTrigger>.Instance.SendTriggerCmd(triggerFailTriggerId);
			}
		}
	}
}
