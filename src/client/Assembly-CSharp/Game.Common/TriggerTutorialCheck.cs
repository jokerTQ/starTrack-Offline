using Game.Core.Common;
using Game.Design;
using Game.Player.Trigger;
using TitanUtil;
using UnityEngine;

namespace Game.Common
{
	public sealed class TriggerTutorialCheck : MonoBehaviour
	{
		[SerializeField]
		private int[] _triggerId;

		private UIButton _button;

		private GlobalTutorialCtrl _tutorialCtrl;

		private void Start()
		{
			_tutorialCtrl = BR.GGameRuntime.GetGlobalComponent<GlobalTutorialCtrl>();
			SingletonBase<PlayerTrigger>.Instance.Event.AddNotExistListener(3, OnConditionChangedEvent);
			CheckAndDisableOther();
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerTrigger>.Instance.Event.RemoveListener(3, OnConditionChangedEvent);
			}
		}

		private void OnConditionChangedEvent(TriggerEvent e)
		{
			if (SingletonBase<PlayerTrigger>.Instance.conditionChangeFlag)
			{
				SingletonBase<PlayerTrigger>.Instance.conditionChangeFlag = false;
				if ((bool)_tutorialCtrl && _tutorialCtrl.Clickable.Count > 0)
				{
					_tutorialCtrl.Clickable.Clear();
				}
			}
			CheckAndDisableOther();
		}

		private void CheckAndDisableOther()
		{
			if (_tutorialCtrl == null || !BR.GRTDesignMgr.HasForm<R_DesignTriggerForm>())
			{
				return;
			}
			if (_triggerId == null)
			{
				Log.Warn("TriggerTutorialCheck沒有填入條件:{0}", NGUITools.GetHierarchy(base.gameObject));
				return;
			}
			for (int i = 0; i < _triggerId.Length; i++)
			{
				if (_triggerId[i] == 0)
				{
					Log.Warn("TriggerTutorialCheck的條件檢查trigger不該為0:{0}", NGUITools.GetHierarchy(base.gameObject));
				}
				if (TriggerUtil.CheckAllConditions(_triggerId[i]))
				{
					_tutorialCtrl.Clickable.Add(base.gameObject);
					break;
				}
			}
		}
	}
}
