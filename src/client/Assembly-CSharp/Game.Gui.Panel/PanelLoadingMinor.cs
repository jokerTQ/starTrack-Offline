using Game.Core.Gui.Panel;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelLoadingMinor : PanelBase
	{
		[SerializeField]
		private UIPlayTween _fadeIn;

		[SerializeField]
		private UIPlayTween _fadeOut;

		private bool _isClosed;

		public UIPanel UIPanel { get; private set; }

		public void Open()
		{
			if (_isClosed)
			{
				_isClosed = false;
				_fadeOut.Stop();
				base.gameObject.SetGoActive(bActive: true);
			}
		}

		public void Close()
		{
			if (!_isClosed)
			{
				_isClosed = true;
				_fadeIn.Stop();
				End();
			}
		}

		private void End()
		{
			_fadeOut.Play(forward: false);
		}

		private void Begin()
		{
			_fadeIn.Play(forward: true);
		}

		protected override void OnPanelAwake()
		{
			UIPanel = GetComponent<UIPanel>();
			EventDelegate.Add(_fadeOut.onFinished, OnFadeOutFinished);
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			_isClosed = false;
			Begin();
		}

		protected override void OnPanelDisable()
		{
			_isClosed = true;
		}

		protected override void OnPanelDestroy()
		{
		}

		private void OnFadeOutFinished()
		{
			base.gameObject.SetGoActive(bActive: false);
		}
	}
}
