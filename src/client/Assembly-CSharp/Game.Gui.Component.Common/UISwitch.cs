using System;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public abstract class UISwitch : MonoBehaviour
	{
		[SerializeField]
		protected UIPlayTween _playIn;

		[SerializeField]
		protected UIPlayTween _playOut;

		[SerializeField]
		protected bool _needSwitchActive = true;

		public Action OnInFinish { get; set; }

		public Action OnOutFinish { get; set; }

		public bool NeedShow { get; protected set; }

		protected virtual void OnDestroy()
		{
			OnInFinish = null;
			OnOutFinish = null;
		}

		public void PlayIn()
		{
			if (_needSwitchActive)
			{
				base.gameObject.SetGoActive(bActive: true);
			}
			_playIn.Play(forward: true);
		}

		public void OnUIPlayIn()
		{
			OnEnter();
		}

		public void PlayOut()
		{
			_playOut.Play(forward: true);
		}

		public void OnUIPlayOut()
		{
			OnLeave();
		}

		protected abstract void OnEnter();

		protected virtual void OnLeave()
		{
			if (_needSwitchActive)
			{
				base.gameObject.SetGoActive(bActive: false);
			}
			OutFinished();
		}

		protected void InFinished()
		{
			if (OnInFinish != null)
			{
				OnInFinish();
			}
		}

		protected void OutFinished()
		{
			if (OnOutFinish != null)
			{
				OnOutFinish();
			}
		}
	}
}
