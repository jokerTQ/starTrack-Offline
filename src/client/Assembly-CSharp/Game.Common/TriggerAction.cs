using Game.Core.Common;
using Game.Player.Trigger;
using TitanUtil;
using UnityEngine;

namespace Game.Common
{
	public sealed class TriggerAction : MonoBehaviour
	{
		[SerializeField]
		private int _triggerId;

		private UIButton _button;

		private UIButton Button
		{
			get
			{
				if (_button == null)
				{
					_button = GetComponent<UIButton>();
				}
				return _button;
			}
		}

		private void Awake()
		{
			UIButton component = base.gameObject.GetComponent<UIButton>();
			if (component != null)
			{
				EventDelegate.Add(component.onClick, onClick_Response);
			}
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				UIButton component = base.gameObject.GetComponent<UIButton>();
				if (component != null)
				{
					EventDelegate.Remove(component.onClick, onClick_Response);
				}
			}
		}

		private void onClick_Response()
		{
			if (BR.IsInGame && TriggerUtil.IsTriggerable(_triggerId))
			{
				if (BR.GDeveLog)
				{
					Log.Info("========== TriggerAction onClick_Response ===========");
				}
				SingletonBase<PlayerTrigger>.Instance.SendTriggerCmd(_triggerId);
			}
		}
	}
}
