using UnityEngine;

namespace Game.Battle.Common
{
	public class UiBatCancelBtnCtrl : MonoBehaviour
	{
		[SerializeField]
		private UIButton _cancelBtn;

		[SerializeField]
		private UIPlayTween _playIn;

		[SerializeField]
		private UIPlayTween _playOut;

		public UIButton CancelBtn
		{
			get
			{
				return _cancelBtn;
			}
			set
			{
				_cancelBtn = value;
			}
		}

		public void OnShow()
		{
			PlayIn();
		}

		public void OnHide()
		{
			PlayOut();
		}

		private void PlayIn()
		{
			if (!BR.IsShuttingdown)
			{
				_playIn.Play(forward: true);
			}
		}

		private void PlayOut()
		{
			if (!BR.IsShuttingdown)
			{
				_playOut.Play(forward: true);
			}
		}
	}
}
