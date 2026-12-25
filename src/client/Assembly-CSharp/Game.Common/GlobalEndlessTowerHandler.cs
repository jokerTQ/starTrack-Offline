using Game.Core.Common;
using Game.Core.Common.Global;
using Game.Player.EndlessTower;
using Game.Player.Quest;
using UnityEngine;

namespace Game.Common
{
	[GameGlobal(typeof(GlobalEndlessTowerHandler))]
	public class GlobalEndlessTowerHandler : MonoBehaviour
	{
		private void Awake()
		{
			SingletonBase<PlayerEndlessTower>.Instance.Event.AddNotExistListener(5, OnStageStart);
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerEndlessTower>.Instance.Event.RemoveExistListener(5, OnStageStart);
			}
		}

		private void OnStageStart(PlayerEndlessTowerEvent evt)
		{
			int args = evt.GetArgs<int>(0);
			QuestStatus status = QuestUtil.GetStatus(args);
			SingletonBase<PlayerEndlessTower>.Instance.IsCurrentQuestComplete = status == QuestStatus.Completed;
		}
	}
}
