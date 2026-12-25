using System.Collections.Generic;
using Game.Gui.Panel.Notifier.Updater;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Panel.Notifier
{
	public class NotifierCtrl : MonoBehaviour
	{
		[SerializeField]
		private int _typeId;

		[SerializeField]
		private UIPlayTween _tweenIn;

		[SerializeField]
		private float _duration;

		[SerializeField]
		private List<UIEventTrigger> _closes;

		[SerializeField]
		private List<NotifyUpdater> _updaters;

		public PanelRewardNotifier Parent { get; set; }

		public int TypeId => _typeId;

		private void OnEnable()
		{
			if (_tweenIn != null)
			{
				_tweenIn.Play(forward: true);
			}
			if (_duration > 0f)
			{
				Timing.RunCoroutine(CloseCoroutine(), GetInstanceID());
			}
			if (_closes != null)
			{
				for (int i = 0; i < _closes.Count; i++)
				{
					EventDelegate.Set(_closes[i].onClick, Close);
				}
			}
		}

		public void UpdateInfo(object[] args)
		{
			if (_updaters == null)
			{
				return;
			}
			for (int i = 0; i < _updaters.Count; i++)
			{
				NotifyUpdater notifyUpdater = _updaters[i];
				if (notifyUpdater != null)
				{
					notifyUpdater.UpdateNotifier(args);
				}
			}
		}

		public void Close()
		{
			base.gameObject.SetGoActive(bActive: false);
			Parent.Reset();
			Timing.KillCoroutines(GetInstanceID());
		}

		private IEnumerator<float> CloseCoroutine()
		{
			yield return Timing.WaitForSeconds(_duration);
			Close();
		}
	}
}
