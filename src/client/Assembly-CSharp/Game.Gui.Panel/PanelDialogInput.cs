using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Gui.Component.BraceInput;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelDialogInput : PanelBase
	{
		public delegate void SendRequet(string input);

		[SerializeField]
		private UIPlayTween _FadeIn;

		[SerializeField]
		private UIPlayTween _FadeOut;

		[SerializeField]
		private BRInput mInput;

		[SerializeField]
		private UILabel mTitle;

		[SerializeField]
		private UIButton mBtnSubmit;

		[SerializeField]
		private UIButton mBtnCancel;

		public SendRequet SubmitRequest;

		private EventDispatcher<PanelDialogInputEvent> _event;

		public EventDispatcher<PanelDialogInputEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelDialogInputEvent>();
				}
				return _event;
			}
		}

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
			EventDelegate.Add(mInput.onSubmit, onSubmit_Input);
			EventDelegate.Add(mBtnSubmit.onClick, mInput.Submit);
			EventDelegate.Add(mBtnCancel.onClick, onClick_Cancel);
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
		}

		private void onSubmit_Input()
		{
			if (!mInput.hasResidue)
			{
				if (SubmitRequest != null)
				{
					SubmitRequest(mInput.value);
				}
				SubmitRequest = null;
			}
		}

		private void onClick_Cancel()
		{
			BR.GCorePanelMgr.ClosePanel("panel_dialog_input");
		}
	}
}
